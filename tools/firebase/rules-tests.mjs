import {createRequire} from 'node:module';
import {readFileSync} from 'node:fs';
import {resolve,dirname} from 'node:path';
import {fileURLToPath} from 'node:url';
import assert from 'node:assert/strict';
const base=dirname(fileURLToPath(import.meta.url));
const require=createRequire(process.env.FIREBASE_TEST_PACKAGE || resolve(base,'package.json'));
const {initializeTestEnvironment,assertSucceeds,assertFails}=require('@firebase/rules-unit-testing');
const {collection,doc,endBefore,getCountFromServer,getDoc,getDocs,limit,orderBy,query,setDoc,deleteDoc,writeBatch,serverTimestamp}=require('firebase/firestore');
if(process.env.FIRESTORE_EMULATOR_HOST!=='127.0.0.1:8085') throw Error('Refusing tests without the isolated localhost Firestore emulator.');
const env=await initializeTestEnvironment({projectId:'haychoriypaty',firestore:{host:'127.0.0.1',port:8085,rules:readFileSync(resolve(base,'../../firebase/firestore.rules'),'utf8')}});
const alice=env.authenticatedContext('alice',{firebase:{sign_in_provider:'google.com'}}).firestore();
const bob=env.authenticatedContext('bob',{firebase:{sign_in_provider:'google.com'}}).firestore();
const anonymous=env.authenticatedContext('alice',{firebase:{sign_in_provider:'anonymous'}}).firestore();
const unauth=env.unauthenticatedContext().firestore();
const current=db=>doc(db,'players/alice/state/current');
function commit(db,revision,id,options={}) {
  const batch=writeBatch(db), hash='f'.repeat(64), matchId=options.matchId||'';
  const state={schemaVersion:1,uid:'alice',revision,operationId:id,payloadHash:hash,snapshot:'{"version":4}',unlockedLevel:2,balanceCents:250,stockUnits:Array(10).fill(0),updatedAt:serverTimestamp(),...(options.state||{})};
  for(const key of options.omitState||[]) delete state[key];
  if(!options.skipState) batch.set(current(db),state);
  if(!options.skipReceipt) batch.set(doc(db,'players/alice/operations/'+id),{schemaVersion:1,uid:'alice',operationId:id,revision,previousRevision:revision-1,payloadHash:hash,matchId,createdAt:serverTimestamp(),...(options.receipt||{})});
  if(matchId && !options.skipMatch) { const matchRef=doc(db,'players/alice/matches/'+matchId); const match={schemaVersion:1,uid:'alice',id:matchId,attemptId:matchId,operationId:id,revision,level:2,grossSalesCents:500,rewardCents:250,salesByProduct:Array(7).fill(0),hiresByRole:Array(5).fill(0),stockConsumed:Array(10).fill(0),stockRemaining:Array(10).fill(0),committedAt:serverTimestamp(),utc:'2026-10-16T00:00:00Z',club:'Test club',result:'won',won:true,abandoned:false,elapsedSeconds:50,hireSpendCents:0,speedSpendCents:0,initialCoinsCents:100,leftoverCents:0,halfSalesRewardCents:250,leftoverBonusCents:0,progressionBonusCents:0,customersAttended:0,customersLost:0,ordersCompleted:0,recordsReached:0,bonusScore:0,bonusStars:0,bonusDeliveries:0,bonusCompletedOrders:0,bonusTickets:0,bonusUpgrades:'',...(options.match||{})}; for(const key of options.omitMatch||[]) delete match[key]; batch.set(matchRef,match); }
  return batch.commit();
}
let passed=0; const names=new Set();
async function check(name,action){assert(!names.has(name),'duplicate check name: '+name);names.add(name);await action();passed++;console.log('PASS '+name);}
try {
  const leagueRow=(db,uid)=>doc(db,'leaderboard/'+uid);
  const setNickname=(db,uid,nickname)=>setDoc(leagueRow(db,uid),
    {schemaVersion:1,uid,nickname,points:0,wonLevels:0,updatedAt:serverTimestamp()});
  const levelRow=(db,uid='alice',board='v1-11')=>doc(db,'levelLeaderboards/'+board+'/scores/'+uid);
  const score=(uid='alice',nickname='Hincha Alice',milliseconds=132340)=>({uid,nickname,milliseconds,achievedAt:serverTimestamp()});
  await check('level board rejects unpublished nickname',()=>assertFails(setDoc(levelRow(alice),score())));
  await check('level board accepts a first eligible shape for its owner',async()=>{
    await assertSucceeds(setNickname(alice,'alice','Hincha Alice'));
    await assertSucceeds(setDoc(levelRow(alice),score()));
  });
  await check('level board readable by signed-in Google players only',async()=>{
    await assertSucceeds(getDoc(levelRow(bob)));
    await assertFails(getDoc(levelRow(unauth))); await assertFails(getDoc(levelRow(anonymous)));
  });
  await check('level board rejects other UID, invalid board, and private fields',async()=>{
    await assertFails(setDoc(levelRow(bob),score()));
    await assertFails(setDoc(levelRow(alice,'alice','v1-15'),score()));
    await assertFails(setDoc(levelRow(alice,'alice','v1-0'),{...score(),email:'not allowed'}));
  });
  await check('level board rejects a worse time, a tie timestamp reset, and deletion',async()=>{
    await assertFails(setDoc(levelRow(alice),score('alice','Hincha Alice',132350)));
    await assertFails(setDoc(levelRow(alice),score()));
    await assertFails(deleteDoc(levelRow(alice)));
  });
  await check('level board allows improvement and published rename without retimestamping',async()=>{
    await assertSucceeds(setDoc(levelRow(alice),score('alice','Hincha Alice',132330)));
    const before=(await getDoc(levelRow(alice))).data().achievedAt;
    await assertFails(setDoc(levelRow(alice),{nickname:'Otro Apodo'},{merge:true}));
    await assertSucceeds(setNickname(alice,'alice','Otro Apodo'));
    await assertSucceeds(setDoc(levelRow(alice),{nickname:'Otro Apodo'},{merge:true}));
    assert(before.isEqual((await getDoc(levelRow(alice))).data().achievedAt));
  });
  await check('level board sorts equal marks by earlier registration and counts the same order',async()=>{
    await assertSucceeds(setNickname(bob,'bob','Hincha Bob'));
    await assertSucceeds(setDoc(levelRow(bob,'bob'),score('bob','Hincha Bob',132330)));
    const board=query(collection(alice,'levelLeaderboards/v1-11/scores'),orderBy('milliseconds'),orderBy('achievedAt'));
    const top=await getDocs(query(board,limit(10)));
    assert.deepEqual(top.docs.map(row=>row.id),['alice','bob']);
    const own=await getDoc(levelRow(bob,'bob'));
    const above=await getCountFromServer(query(board,endBefore(own)));
    assert.equal(above.data().count+1,2);
  });
  const tdRow=(db,uid='alice',board='v2-9')=>levelRow(db,uid,board);
  const tdScore=(customers,milliseconds,uid='alice',nickname='Otro Apodo')=>({
    ...score(uid,nickname,milliseconds),customers,
  });
  await check('TD v2 accepts zero customers and enforces version and limits',async()=>{
    await assertSucceeds(setDoc(tdRow(alice),tdScore(0,800)));
    await assertFails(setDoc(tdRow(alice,'alice','v2-11'),tdScore(1,800)));
    await assertFails(setDoc(tdRow(alice,'alice','v2-13'),score('alice','Otro Apodo',800)));
    await assertFails(setDoc(tdRow(alice,'alice','v2-13'),tdScore(441,900)));
    await assertFails(setDoc(tdRow(alice),tdScore(121,800)));
    await assertFails(setDoc(tdRow(alice),tdScore(1.5,800)));
    await assertFails(setDoc(tdRow(bob),tdScore(1,800)));
    await assertFails(setDoc(levelRow(alice),tdScore(1,800)));
    await assertFails(getDoc(tdRow(unauth)));
    await assertFails(deleteDoc(tdRow(alice)));
  });
  await check('TD v2 prioritizes more customers then shorter time and keeps timestamp on rename',async()=>{
    await assertSucceeds(setDoc(tdRow(alice),tdScore(10,20000)));
    await assertFails(setDoc(tdRow(alice),tdScore(9,19000)));
    await assertFails(setDoc(tdRow(alice),tdScore(10,21000)));
    await assertSucceeds(setDoc(tdRow(alice),tdScore(10,19555)));
    await assertFails(setDoc(tdRow(alice),tdScore(10,19555)));
    const before=(await getDoc(tdRow(alice))).data().achievedAt;
    await assertSucceeds(setNickname(alice,'alice','Parrilla Alice'));
    await assertSucceeds(setDoc(tdRow(alice),{nickname:'Parrilla Alice'},{merge:true}));
    assert(before.isEqual((await getDoc(tdRow(alice))).data().achievedAt));
  });
  await check('TD v2 uses customer/time/server order for top and own cursor',async()=>{
    await assertSucceeds(setDoc(tdRow(bob,'bob'),tdScore(11,30000,'bob','Hincha Bob')));
    const board=query(collection(alice,'levelLeaderboards/v2-9/scores'),orderBy('customers','desc'),orderBy('milliseconds'),orderBy('achievedAt'));
    const ids=async()=> (await getDocs(query(board,limit(10)))).docs.map(row=>row.id);
    assert.deepEqual(await ids(),['bob','alice']);
    assert.equal((await getCountFromServer(query(board,endBefore(await getDoc(tdRow(alice)))))).data().count+1,2);
    await assertSucceeds(setDoc(tdRow(alice),tdScore(11,30000,'alice','Parrilla Alice')));
    assert.deepEqual(await ids(),['bob','alice'],'same count and time preserve earlier server registration');
    await assertSucceeds(setDoc(tdRow(alice),tdScore(11,29999,'alice','Parrilla Alice')));
    assert.deepEqual(await ids(),['alice','bob']);
  });
  await check('anonymous/no session cannot read',()=>assertFails(getDoc(current(unauth))));
  await check('owner atomic create with receipt',()=>assertSucceeds(commit(alice,1,'a'.repeat(32))));
  await check('owner can read',()=>assertSucceeds(getDoc(current(alice))));
  await check('different UID cannot read',()=>assertFails(getDoc(current(bob))));
  await check('anonymous provider cannot reuse an owner UID',()=>assertFails(getDoc(current(anonymous))));
  await check('different UID cannot write',()=>assertFails(commit(bob,2,'b'.repeat(32))));
  await check('state-only overwrite denied',()=>assertFails(setDoc(current(alice),{balanceCents:999},{merge:true})));
  await check('result/state/receipt atomic update',()=>assertSucceeds(commit(alice,2,'c'.repeat(32),{matchId:'d'.repeat(32)})));
  await check('receipt cannot be rewritten',()=>assertFails(setDoc(doc(alice,'players/alice/operations/'+'c'.repeat(32)),{revision:99},{merge:true})));
  await check('result cannot be deleted',()=>assertFails(deleteDoc(doc(alice,'players/alice/matches/'+'d'.repeat(32)))));
  await check('out of order revision denied',()=>assertFails(commit(alice,4,'e'.repeat(32))));
  await check('stale offline branch denied',()=>assertFails(commit(alice,2,'f'.repeat(32))));
  await check('negative balance denied',()=>assertFails(commit(alice,3,'1'.repeat(32),{state:{balanceCents:-1}})));
  await check('negative ingredient units denied',()=>assertFails(commit(alice,3,'2'.repeat(32),{state:{stockUnits:[-1,0,0,0,0,0,0,0,0,0]}})));
  await check('unapproved fields denied',()=>assertFails(commit(alice,3,'3'.repeat(32),{state:{publicProfile:true}})));
  await check('arbitrary document denied',()=>assertFails(setDoc(doc(alice,'players/alice/state/anything'),{balance:2})));
  await check('concurrent devices: exactly one revision wins',async()=>{
    const result=await Promise.allSettled([commit(alice,3,'4'.repeat(32)),commit(alice,3,'5'.repeat(32))]);
    assert.equal(result.filter(r=>r.status==='fulfilled').length,1);assert.equal((await getDoc(current(alice))).data().revision,3);
  });
  await check('invalid result rolls back state and receipt',async()=>{
    await assertFails(commit(alice,4,'6'.repeat(32),{matchId:'7'.repeat(32),match:{salesByProduct:[]}}));
    assert.equal((await getDoc(current(alice))).data().revision,3);
    assert.equal((await getDoc(doc(alice,'players/alice/operations/'+'6'.repeat(32)))).exists(),false);
  });
  await check('negative history inventory denied',()=>assertFails(commit(alice,4,'8'.repeat(32),{matchId:'9'.repeat(32),match:{stockConsumed:[-1,0,0,0,0,0,0,0,0,0]}})));
  await check('unexpected history fields denied',()=>assertFails(commit(alice,4,'8'.repeat(32),{matchId:'9'.repeat(32),match:{admin:true}})));
  await check('inconsistent reward components denied',()=>assertFails(commit(alice,4,'8'.repeat(32),{matchId:'9'.repeat(32),match:{rewardCents:999}})));
  // All three outcomes use the complete production DTO and nonzero list entries.
  const sales=[1,2,3,4,5,6,7], hires=[1,2,3,4,5], inventory=[10,11,12,13,14,15,16,17,18,19];
  let serial=100;
  const unique=()=> (++serial).toString(16).padStart(32,'0');
  for(const [revision,result] of [[4,'won'],[5,'lost'],[6,'abandoned']]) {
    const match={result,won:result==='won',abandoned:result==='abandoned',salesByProduct:sales,hiresByRole:hires,
      stockConsumed:Array(10).fill(1),stockRemaining:inventory,customersAttended:5,customersLost:2,ordersCompleted:3,
      hireSpendCents:100,speedSpendCents:200,elapsedSeconds:12.5,recordsReached:result==='abandoned'?0:3,
      rewardCents:result==='abandoned'?0:250,halfSalesRewardCents:result==='abandoned'?0:250};
    await check('full DTO '+result+' atomic commit',()=>assertSucceeds(commit(alice,revision,unique(),{matchId:unique(),state:{stockUnits:inventory},match})));
  }
  await check('Huracan bonus DTO with level 11 atomic commit',()=>assertSucceeds(commit(alice,7,unique(),{matchId:unique(),state:{stockUnits:inventory},match:{
    level:11,club:'Huracán / Parque Patricios',stockRemaining:inventory,bonusScore:6500,bonusStars:2,bonusDeliveries:64,
    bonusCompletedOrders:14,bonusTickets:1,bonusUpgrades:'OTRO PARRILLERO | COCA EXPRESS'
  }})));
  await check('Argentinos Juniors DTO with level 12 atomic commit',()=>assertSucceeds(commit(alice,8,unique(),{matchId:unique(),state:{stockUnits:inventory},match:{
    level:12,club:'Argentinos Juniors / La Paternal',stockRemaining:inventory
  }})));
  const deny=async(name,options)=>check(name,()=>assertFails(commit(alice,9,unique(),{matchId:unique(),state:{stockUnits:inventory},match:{stockRemaining:inventory},...options})));
  // Independent invalid field cases are evaluated from the same valid base revision.
  for(const [field,value] of Object.entries({schemaVersion:2,uid:'bob',id:'0'.repeat(32),attemptId:'0'.repeat(32),operationId:'bad',revision:1.5,
    level:15,grossSalesCents:-1,rewardCents:-1,committedAt:new Date(0),utc:3,club:5,elapsedSeconds:-1,won:1,abandoned:1,
    result:'unknown',hireSpendCents:-1,speedSpendCents:-1,initialCoinsCents:-1,leftoverCents:-1,halfSalesRewardCents:-1,
    leftoverBonusCents:-1,progressionBonusCents:-1,customersAttended:-1,customersLost:-1,ordersCompleted:-1,recordsReached:4,
    bonusScore:-1,bonusStars:4,bonusDeliveries:-1,bonusCompletedOrders:-1,bonusTickets:3,bonusUpgrades:'x'.repeat(513)})) {
    await deny('match invalid '+field,{match:{stockRemaining:inventory,[field]:value}});
  }
  for(const field of ['grossSalesCents','rewardCents','hireSpendCents','speedSpendCents','initialCoinsCents','leftoverCents',
    'halfSalesRewardCents','leftoverBonusCents','progressionBonusCents','customersAttended','customersLost','ordersCompleted','recordsReached',
    'bonusScore','bonusStars','bonusDeliveries','bonusCompletedOrders','bonusTickets'])
    await deny('match noninteger '+field,{match:{stockRemaining:inventory,[field]:0.5}});
  await deny('match utc oversized',{match:{stockRemaining:inventory,utc:'x'.repeat(65)}});
  await deny('match club oversized',{match:{stockRemaining:inventory,club:'x'.repeat(129)}});
  await deny('match won flags inconsistent',{match:{stockRemaining:inventory,won:false}});
  await deny('match lost flags inconsistent',{match:{stockRemaining:inventory,result:'lost',abandoned:true}});
  await deny('match abandoned reward forbidden',{match:{stockRemaining:inventory,result:'abandoned',won:false,abandoned:true}});
  await deny('match remaining stock differs from committed inventory',{match:{stockRemaining:Array(10).fill(0)}});
  for(const [field,length] of [['salesByProduct',7],['hiresByRole',5],['stockConsumed',10]]) {
    await deny(field+' wrong length',{match:{stockRemaining:inventory,[field]:Array(length-1).fill(0)}});
    await deny(field+' wrong type',{match:{stockRemaining:inventory,[field]:'bad'}});
    for(let i=0;i<length;i++) for(const bad of [-1,0.5]) {
      const a=Array(length).fill(0);a[i]=bad;
      await deny(field+' slot '+i+' invalid '+bad,{match:{stockRemaining:inventory,[field]:a}});
    }
  }
  for(const field of ['id','attemptId','uid','operationId','revision','schemaVersion','committedAt','utc','level','club','result','won','abandoned','elapsedSeconds',
    'salesByProduct','grossSalesCents','hireSpendCents','speedSpendCents','initialCoinsCents','leftoverCents','halfSalesRewardCents','leftoverBonusCents',
    'progressionBonusCents','rewardCents','stockConsumed','stockRemaining','hiresByRole','customersAttended','customersLost','ordersCompleted','recordsReached',
    'bonusScore','bonusStars','bonusDeliveries','bonusCompletedOrders','bonusTickets','bonusUpgrades'])
    await deny('match required '+field,{omitMatch:[field]});
  for(const [field,value] of Object.entries({schemaVersion:2,uid:'bob',revision:7.5,operationId:'bad',payloadHash:'bad',snapshot:'',
    unlockedLevel:11,balanceCents:0.5,stockUnits:[],updatedAt:new Date(0)}))
    await deny('state invalid '+field,{state:{stockUnits:inventory,[field]:value}});
  await deny('state snapshot oversized',{state:{stockUnits:inventory,snapshot:'x'.repeat(450001)}});
  for(let i=0;i<10;i++) {const a=[...inventory];a[i]=0.5;await deny('state stock slot noninteger '+i,{state:{stockUnits:a},match:{stockRemaining:a}});}
  for(const [field,value] of Object.entries({schemaVersion:2,uid:'bob',operationId:'bad',revision:8,previousRevision:5,payloadHash:'bad',matchId:'bad',createdAt:new Date(0)}))
    await deny('receipt invalid '+field,{receipt:{[field]:value}});
  await deny('match without new receipt denied',{skipReceipt:true});
  await deny('match receipt points elsewhere denied',{receipt:{matchId:'0'.repeat(32)}});
  await deny('receipt declaring absent match denied',{skipMatch:true});
  await deny('receipt without new state denied',{skipState:true});
  await check('match cannot be rewritten',()=>assertFails(setDoc(doc(alice,'players/alice/matches/'+'d'.repeat(32)),{grossSalesCents:1},{merge:true})));
  await check('receipt cannot be deleted',()=>assertFails(deleteDoc(doc(alice,'players/alice/operations/'+'c'.repeat(32)))));
  await check('current state cannot be deleted',()=>assertFails(deleteDoc(current(alice))));
  assert.equal((await getDoc(current(alice))).data().revision,8,'all malformed atomic batches must leave state untouched');
  const commitRankingMatch=(revision,ranking)=>commit(alice,revision,unique(),{
    matchId:unique(),state:{stockUnits:inventory},match:{stockRemaining:inventory,...ranking},
  });
  await check('new client unranked match writes both zero fields',()=>assertSucceeds(commitRankingMatch(9,{
    result:'lost',won:false,levelRankingVersion:0,levelRankingMilliseconds:0,
  })));
  await check('new client ranked win writes both fields atomically',()=>assertSucceeds(commitRankingMatch(10,{
    level:14,levelRankingVersion:1,levelRankingMilliseconds:12347,
  })));
  await check('older client can still omit both ranking fields',()=>assertSucceeds(commitRankingMatch(11,{})));
  await check('TD v2 terminal loss can commit a partial mark',()=>assertSucceeds(commitRankingMatch(12,{
    level:13,result:'lost',won:false,ordersCompleted:174,customersAttended:174,levelRankingVersion:2,levelRankingMilliseconds:192450,
  })));
  await check('TD v2 terminal win can commit the full mark',()=>assertSucceeds(commitRankingMatch(13,{
    level:10,ordersCompleted:440,customersAttended:440,levelRankingVersion:2,levelRankingMilliseconds:372340,
  })));
  for (const [name,ranking] of [
    ['version only',{levelRankingVersion:0}],
    ['milliseconds only',{levelRankingMilliseconds:0}],
    ['unknown version',{level:9,levelRankingVersion:3,levelRankingMilliseconds:1}],
    ['TD v2 on normal level',{level:11,levelRankingVersion:2,levelRankingMilliseconds:1}],
    ['TD v2 over customer limit',{level:9,ordersCompleted:121,levelRankingVersion:2,levelRankingMilliseconds:10}],
    ['TD v2 abandoned',{level:14,result:'abandoned',won:false,abandoned:true,rewardCents:0,halfSalesRewardCents:0,
      levelRankingVersion:2,levelRankingMilliseconds:10}],
    ['zero ranked mark',{levelRankingVersion:1,levelRankingMilliseconds:0}],
    ['mark without version',{levelRankingVersion:0,levelRankingMilliseconds:1}],
    ['negative mark',{levelRankingVersion:1,levelRankingMilliseconds:-1}],
    ['mark over limit',{levelRankingVersion:1,levelRankingMilliseconds:3600001}],
    ['fractional mark',{levelRankingVersion:1,levelRankingMilliseconds:1.5}],
    ['string mark',{levelRankingVersion:1,levelRankingMilliseconds:'1'}],
    ['ranked loss',{result:'lost',won:false,levelRankingVersion:1,levelRankingMilliseconds:1}],
  ]) await check('match ranking rejects '+name,()=>assertFails(commitRankingMatch(14,ranking)));
  assert.equal((await getDoc(current(alice))).data().revision,13,'invalid ranking data must not partially commit');
  console.log(`RULES_RESULT ${passed}/${passed} passed — isolated emulator only, no production reads/writes.`);
} finally {await env.cleanup();}
