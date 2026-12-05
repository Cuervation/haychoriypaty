import base64, hashlib, json, time, urllib.request, urllib.error, uuid, sys
# Fixture sintético. Nunca envía a Firebase real. Uso: python3 diagnostico-firestore.py PUERTO head|local|local-cas
PORT = int(sys.argv[1])
MODE = sys.argv[2]
assert 1024 <= PORT <= 65535 and MODE in ('head', 'local', 'local-cas')
PROJECT='demo-hcyp-release-audit'
ORIGIN=f'http://127.0.0.1:{PORT}'
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, *args, **kwargs): return None
LOCAL = urllib.request.build_opener(urllib.request.ProxyHandler({}), NoRedirect())

DB=f'projects/{PROJECT}/databases/(default)'
BASE=f'{ORIGIN}/v1/{DB}'
def b64(obj): return base64.urlsafe_b64encode(json.dumps(obj,separators=(',',':')).encode()).decode().rstrip('=')
def token(uid,provider):
    now=int(time.time())
    return b64({'alg':'none','typ':'JWT'})+'.'+b64({'iss':'https://securetoken.google.com/'+PROJECT,'aud':PROJECT,'iat':now,'auth_time':now,'exp':now+3600,'sub':uid,'user_id':uid,'firebase':{'sign_in_provider':provider,'identities':{}}})+'.'
def call(path,uid,provider='google.com',body=None):
    headers={'Authorization':'Bearer '+token(uid,provider),'Content-Type':'application/json'}
    req=urllib.request.Request(BASE+path,json.dumps(body).encode() if body is not None else None,headers)
    try:
        with LOCAL.open(req,timeout=15) as response: return response.status,response.read().decode()
    except urllib.error.HTTPError as exc: return exc.code,exc.read().decode()
def atom(value):
    if isinstance(value,bool): return {'booleanValue':value}
    if isinstance(value,int): return {'integerValue':str(value)}
    if isinstance(value,float): return {'doubleValue':value}
    if isinstance(value,list): return {'arrayValue':{'values':[atom(v) for v in value]}}
    if value is None: return {'nullValue':None}
    return {'stringValue':value}
def wr(doc, fields, timestamp):
    return {'update':{'name':doc,'fields':{k:atom(v) for k,v in fields.items()}},'updateTransforms':[{'fieldPath':timestamp,'setToServerValue':'REQUEST_TIME'}]}
def scenario(uid,revision,provider='google.com',variant=None, ids=None):
    op, match=ids or (uuid.uuid4().hex, uuid.uuid4().hex if variant is not None else '')
    inventory=[9,2,12,8,4,0,3,2,1,11]
    snapshot=json.dumps({'version':9,'unlockedLevel':10,'market':{'balanceCents':2000,'stockUnits':inventory}},ensure_ascii=False)
    digest=hashlib.sha256(snapshot.encode()).hexdigest()
    root=f'{DB}/documents/players/{uid}'
    state=dict(uid=uid,schemaVersion=1,revision=revision,operationId=op,payloadHash=digest,snapshot=snapshot,unlockedLevel=10,balanceCents=2000,stockUnits=inventory)
    receipt=dict(uid=uid,schemaVersion=1,revision=revision,operationId=op,previousRevision=revision-1,payloadHash=digest,matchId=match)
    path=[root+'/operations/'+op,root+'/state/current']+([root+'/matches/'+match] if match else [])
    code,body=call('/documents:beginTransaction',uid,provider,{'options':{'readWrite':{}}})
    assert code==200,('begin',code,body)
    tx=json.loads(body)['transaction']
    code,body=call('/documents:batchGet',uid,provider,{'documents':path,'transaction':tx})
    if code!=200:
        return 'read',code,body
    writes=[wr(root+'/state/current',state,'updatedAt'),wr(root+'/operations/'+op,receipt,'createdAt')]
    if match:
        result=dict(uid=uid,schemaVersion=1,revision=revision,operationId=op,id=match,attemptId=match,utc='2026-12-01T03:08:00.0000000Z',level=10,club='Los Redondos',result='lost',won=False,abandoned=False,elapsedSeconds=192.45,levelRankingVersion=2,levelRankingMilliseconds=192450,salesByProduct=[40,20,30,0,65,3,74],grossSalesCents=116000,hireSpendCents=8000,speedSpendCents=3000,equipmentSpendCents=0,initialCoinsCents=4000,leftoverCents=1000,halfSalesRewardCents=500,leftoverBonusCents=0,progressionBonusCents=0,rewardCents=500,stockConsumed=[0]*10,stockRemaining=inventory,hiresByRole=[1,1,2,1,3],customersAttended=117,customersLost=0,ordersCompleted=99,recordsReached=2,bonusScore=0,bonusStars=0,bonusDeliveries=0,bonusCompletedOrders=0,bonusTickets=0,bonusUpgrades='')
        result.update(variant)
        if 'stockRemaining' not in variant: assert result['stockRemaining']==inventory
        writes.append(wr(root+'/matches/'+match,result,'committedAt'))
    code,body=call('/documents:commit',uid,provider,{'writes':writes,'transaction':tx})
    return 'commit',code,body
def check(label,expected_stage,expected_http,uid,rev,provider='google.com',variant=None):
    stage,http,body=scenario(uid,rev,provider,variant)
    print(f'{label}: {stage} HTTP {http}',flush=True)
    if (stage,http)!=(expected_stage,expected_http): raise RuntimeError(body[:2200])
    if http!=200:
        reason=json.loads(body)
        if isinstance(reason,dict): print('  '+reason.get('error',{}).get('status',''),flush=True)

if MODE=='local-cas':
    uid='synthetic-qa-cas'; other='synthetic-qa-separate'
    op, match, alternate, alternate_match=[uuid.uuid4().hex for _ in range(4)]
    def expect(label, got, expected):
        print(f'{label}: {got}',flush=True)
        assert got==expected,(label,got,expected)
    def submit(label, expected, rev, ids):
        expect(label,scenario(uid,rev,variant={},ids=ids)[:2],('commit',expected))
    def read(label, path, owner, http):
        code, body=call('/documents/players/'+uid+'/'+path,owner)
        expect(label,code,http)
        return json.loads(body).get('fields',{})
    def val(d,k,t): return d[k][t]
    expect('Snapshot del dueño (rev 1)',scenario(uid,1)[:2],('commit',200))
    submit('Primer cierre v2 (rev 2)',200,2,(op,match))
    first=read('Recibo tras commit, lectura del dueño','operations/'+op,uid,200)
    submit('Replay de la misma escritura (rev 2)',403,2,(op,match))
    submit('Rama divergente en la misma revision, con otra operacion e intento',403,2,(alternate,alternate_match))
    submit('Recibo existente no puede reutilizarse como revision siguiente',403,3,(op,match))
    state=read('Estado despues de los reenvios','state/current',uid,200)
    expect('Revision sigue en 2',val(state,'revision','integerValue'),'2')
    expect('Operacion del estado sigue siendo la primera',val(state,'operationId','stringValue')==op,True)
    expect('Recibo original inalterado',read('Recibo original tras reenvio','operations/'+op,uid,200)==first,True)
    expect('Match original intacto',val(read('Match original','matches/'+match,uid,200),'operationId','stringValue')==op,True)
    read('Sin recibo de la rama rechazada','operations/'+alternate,uid,404)
    read('Sin match de la rama rechazada','matches/'+alternate_match,uid,404)
    expect('Snapshot separado del segundo usuario',scenario(other,1)[:2],('commit',200))
    for target in ('state/current','operations/'+op,'matches/'+match):
        read('Lectura cruzada rechazada del '+target.split('/')[0],target,other,403)
    submit('Operacion fresca con revision 3',200,3,(alternate,alternate_match))
    expect('Revision final 3',val(read('Estado final','state/current',uid,200),'revision','integerValue'),'3')
    print('fixture_exit=0')
    sys.exit(0)

for level, club, max_orders in [(9,'Camioneros',120),(13,'La Renga',440),(10,'Los Redondos',440),(14,'Peregrinación',440)]:
    for won in (False, True):
        uid=f'sim-{level}-{"win" if won else "loss"}'
        check(f'{uid} prepara snapshot', 'commit', 200, uid, 1)
        fulfilled=max_orders if won else min(117,max_orders-1)
        kwargs=dict(level=level,club=club,result='won' if won else 'lost',won=won,
                    ordersCompleted=fulfilled,customersAttended=fulfilled,recordsReached=0)
        check(f'{uid} resultado TD v2', 'commit', 403 if MODE=='head' else 200, uid, 2, variant=kwargs)

if MODE=='local':
    check('Base Google (snapshot sin partida)', 'commit',200,'sim-owner',1)
    check('Los Redondos: derrota v2 con pedidos parciales', 'commit',200,'sim-owner',2,variant={})
    check('Los Redondos: derrota v2 con cero pedidos', 'commit',200,'sim-owner',3,variant={'ordersCompleted':0,'customersAttended':0,'salesByProduct':[0]*7,'grossSalesCents':0,'halfSalesRewardCents':0,'rewardCents':0,'recordsReached':0})
    check('Control: derrota v2 fuera de rango', 'commit',403,'sim-owner',4,variant={'ordersCompleted':441})
    check('Control: derrota etiquetada como marca v1', 'commit',403,'sim-owner',4,variant={'levelRankingVersion':1})
    check('Control: inventario del resultado no coincide con el estado', 'commit',403,'sim-owner',4,variant={'stockRemaining':[0]*10})
    check('Control: identidad sin proveedor Google', 'read',403,'sim-owner',4,provider='password',variant={})
    check('Control: dueño del match incorrecto', 'commit',403,'sim-owner',4,variant={'uid':'other-user'})
    check('Control: revisión del match no coincide', 'commit',403,'sim-owner',4,variant={'revision':5})
    check('Control: identidad del intento no coincide', 'commit',403,'sim-owner',4,variant={'attemptId':'0'*32})
    check('Control: identificador de operación no coincide', 'commit',403,'sim-owner',4,variant={'operationId':'0'*32})
    check('Control: campo extra no permitido', 'commit',403,'sim-owner',4,variant={'extraUnexpectedField':1})
    check('Control: stock consumido negativo', 'commit',403,'sim-owner',4,variant={'stockConsumed':[-1]+[0]*9})
    check('Control: ventas de tipo no entero', 'commit',403,'sim-owner',4,variant={'salesByProduct':[.5]+[0]*6})
    check('Control: premio no coincide con sus componentes', 'commit',403,'sim-owner',4,variant={'rewardCents':700})
    check('Reintento tras controles no dejó escrituras parciales', 'commit',200,'sim-owner',4,variant={})

    # REST, no replica ni certifica el cliente SDK de Unity. Emula el caso
    # EndBefore(snapshot) que aporta valor de document name al cursor.
    for uid in ('rank-alpha', 'rank-beta'):
        nickname = 'Hincha Alpha' if uid.endswith('alpha') else 'Hincha Beta'
        league = dict(schemaVersion=1, uid=uid, nickname=nickname, points=0, wonLevels=0)
        http, response = call('/documents:commit', uid,
                              body={'writes':[wr(DB+'/documents/leaderboard/'+uid,league,'updatedAt')]})
        assert http == 200, response
        for board in ('v1-0', 'v2-9'):
            score = dict(uid=uid,nickname=nickname,milliseconds=2000)
            if board.startswith('v2'): score['customers'] = 10
            http, response = call('/documents:commit',uid,
                                  body={'writes':[wr(DB+'/documents/levelLeaderboards/'+board+'/scores/'+uid,score,'achievedAt')]})
            assert http == 200, response
        time.sleep(.06)

    for board in ('v1-0', 'v2-9'):
        path = '/documents/levelLeaderboards/'+board
        fields = [('customers','DESCENDING')] if board.startswith('v2') else []
        fields += [('milliseconds','ASCENDING'),('achievedAt','ASCENDING')]
        def order(fields):
            return [{'field':{'fieldPath':name},'direction':direction} for name,direction in fields]
        query = {'from':[{'collectionId':'scores'}],'orderBy':order(fields)}
        http, response = call(path+':runQuery','rank-beta',body={'structuredQuery':query})
        assert http == 200, response
        docs = [entry['document'] for entry in json.loads(response) if 'document' in entry]
        assert [doc['name'].rsplit('/',1)[1] for doc in docs] == ['rank-alpha','rank-beta']
        print(f'Ranking {board}: top REST HTTP {http} en orden esperado (2 filas)',flush=True)
        unauth, _ = call(path+':runQuery','rank-beta','password',body={'structuredQuery':query})
        assert unauth == 403
        print(f'Ranking {board}: proveedor distinto de Google HTTP {unauth}',flush=True)
        values=[docs[1]['fields'][name] for name,_ in fields]
        values.append({'referenceValue':docs[1]['name']})
        query['endAt']={'values':values,'before':True}
        def aggregate(q):
            return call(path+':runAggregationQuery','rank-beta',body={'structuredAggregationQuery':
                         {'structuredQuery':q,'aggregations':[{'count':{},'alias':'above'}]}})
        status, resp = aggregate(query)
        print(f'Ranking {board}: cursor con clave implícita y orderBy sin __name__ HTTP {status}',flush=True)
        if status != 200: print('  '+json.loads(resp)['error']['message'],flush=True)
        explicit=dict(query,orderBy=order(fields+[('__name__','ASCENDING')]))
        alt, body = aggregate(explicit)
        assert alt == 200, body
        count=next(v['result']['aggregateFields']['above']['integerValue']
                   for v in json.loads(body) if 'result' in v)
        assert int(count) == 1,body
        print(f'Ranking {board}: cursor con __name__ explícito HTTP {alt}, posición 2 verificada',flush=True)
