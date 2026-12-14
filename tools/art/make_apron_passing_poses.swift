// Derives the missing in-between walk step of the drinks servers (Cocacolero; the Fernetero recolours the same art)
// from their authored stride poses: head, arms, apron and hips stay; shins and shoes are replaced by the ones the
// same character already has standing and facing the same way, drawn behind. No AI service: every pixel comes from
// the original atlases. Output atlases keep the source layout, so the game uses the same pose rectangles.
//
// Each spec is "stride cell:standing cell" as x,y,w,h from the top-left, copied from the game's pose bounds
// (StreetView.*CocacoleroPoses and StreetWorkerProjection.ExtensionBounds). Re-run from the repository root:
//   swift tools/art/make_apron_passing_poses.swift
import Foundation
import CoreGraphics
import ImageIO

func compose(_ input: String, _ output: String, hipLine: Double, _ specs: [String]) {
  let space = CGColorSpaceCreateDeviceRGB()
  let src = CGImageSourceCreateWithURL(URL(fileURLWithPath: input) as CFURL, nil)!
  let img = CGImageSourceCreateImageAtIndex(src, 0, nil)!
  let W = img.width, H = img.height
  var px = [UInt8](repeating: 0, count: W*H*4)
  CGContext(data: &px, width: W, height: H, bitsPerComponent: 8, bytesPerRow: W*4, space: space, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    .draw(img, in: CGRect(x: 0, y: 0, width: W, height: H))
  var out = px
  struct R { let x, y, w, h: Int }
  func isRed(_ x: Int, _ y: Int) -> Bool { let i = (y*W+x)*4; return px[i+3] > 100 && px[i] > 110 && Int(px[i]) > 2*Int(px[i+1]) + 10 && Int(px[i]) > 2*Int(px[i+2]) + 10 && px[i+1] < 80 }
  func isSkin(_ x: Int, _ y: Int) -> Bool { let i = (y*W+x)*4; return px[i+3] > 100 && px[i] > 170 && px[i+1] > 80 && px[i+1] < 190 && px[i+2] < 140 }
  /// Pixels of the cell that are trousers or shoes: under `from` (share of the height), away from apron and skin, joined to the soles.
  func legs(_ r: R, from: Double, margin: Int) -> [Bool] {
    var keep = [Bool](repeating: false, count: r.w*r.h)
    let top = Int(Double(r.h)*from)
    var near = [Bool](repeating: false, count: r.w*r.h)
    for y in 0..<r.h { for x in 0..<r.w where isRed(r.x+x, r.y+y) || (y < Int(Double(r.h)*0.86) && isSkin(r.x+x, r.y+y)) {
      for dy in -margin...margin { for dx in -margin...margin {
        let nx = x+dx, ny = y+dy
        if nx >= 0 && ny >= 0 && nx < r.w && ny < r.h { near[ny*r.w+nx] = true } } } } }
    func cand(_ x: Int, _ y: Int) -> Bool { y >= top && !near[y*r.w+x] && px[((r.y+y)*W+r.x+x)*4+3] > 0 }
    var stack: [(Int,Int)] = []
    for y in stride(from: r.h-1, through: Int(Double(r.h)*0.9), by: -1) { for x in 0..<r.w where cand(x,y) && !keep[y*r.w+x] { keep[y*r.w+x] = true; stack.append((x,y)) } }
    while let (x,y) = stack.popLast() {
      for (dx,dy) in [(1,0),(-1,0),(0,1),(0,-1)] {
        let nx = x+dx, ny = y+dy
        if nx >= 0 && ny >= 0 && nx < r.w && ny < r.h && !keep[ny*r.w+nx] && cand(nx,ny) { keep[ny*r.w+nx] = true; stack.append((nx,ny)) } } }
    return keep
  }
  /// Horizontal centre of the legs in the hip band.
  func centre(_ r: R, _ m: [Bool]) -> Double {
    var sum = 0.0, n = 0.0
    for y in Int(Double(r.h)*0.70)..<Int(Double(r.h)*0.86) { for x in 0..<r.w where m[y*r.w+x] { sum += Double(x); n += 1 } }
    return n > 0 ? sum/n : Double(r.w)/2
  }
  func bottom(_ r: R) -> Int { for y in stride(from: r.h-1, through: 0, by: -1) { for x in 0..<r.w where px[((r.y+y)*W+r.x+x)*4+3] > 100 { return y } }; return r.h-1 }
  for spec in specs {
    let parts = spec.split(separator: ":").map { $0.split(separator: ",").map { Int($0)! } }
    let a = R(x: parts[0][0], y: parts[0][1], w: parts[0][2], h: parts[0][3]), b = R(x: parts[1][0], y: parts[1][1], w: parts[1][2], h: parts[1][3])
    let strideLegs = legs(a, from: min(0.72, hipLine-0.02), margin: 3)
    var standLegs = legs(b, from: min(0.70, hipLine-0.04), margin: 2)
    // Keep the outline only where it hugs painted trousers or shoes: not the rim around hands and apron.
    let body: [Bool] = (0..<b.w*b.h).map { i in
      let x = i % b.w, y = i / b.w
      if x < 2 || y < 2 || x >= b.w-2 || y >= b.h-2 { return false }
      for dy in -2...2 { for dx in -2...2 { let j = (y+dy)*b.w+x+dx, p = ((b.y+y+dy)*W+b.x+x+dx)*4
        if !standLegs[j] || px[p+3] < 200 || max(px[p], px[p+1], px[p+2]) < 30 { return false } } }
      return true }
    let raw = standLegs
    for y in 0..<b.h { for x in 0..<b.w where raw[y*b.w+x] {
      var near = false
      for dy in -8...8 where !near { for dx in -8...8 { let nx = x+dx, ny = y+dy; if nx >= 0 && ny >= 0 && nx < b.w && ny < b.h && body[ny*b.w+nx] { near = true; break } } }
      if !near { standLegs[y*b.w+x] = false } } }
    let dx = Int((centre(a, strideLegs) - centre(b, legs(b, from: 0.70, margin: 3))).rounded())
    let dy = bottom(a) - bottom(b)
    var upper = [UInt8](repeating: 0, count: a.w*a.h*4)
    // The hips stay from the stride (they meet the apron); only shins and shoes are swapped.
    let hip = Int(Double(a.h)*hipLine)
    var lo = a.w, hi = 0
    for x in 0..<a.w { let bx = x-dx, by = hip-dy; if bx >= 0 && by >= 0 && bx < b.w && by < b.h && standLegs[by*b.w+bx] { lo = min(lo,x); hi = max(hi,x) } }
    func keepsHip(_ x: Int, _ y: Int) -> Bool { y < hip && x > lo+4 && x < hi-4 }
    for y in 0..<a.h { for x in 0..<a.w where !strideLegs[y*a.w+x] || keepsHip(x,y) { for c in 0..<4 { upper[(y*a.w+x)*4+c] = px[((a.y+y)*W+a.x+x)*4+c] } } }
    // The die-cut outline of the removed legs must go with them: keep outline only next to surviving paint.
    let lit: [Bool] = (0..<a.w*a.h).map { upper[$0*4+3] > 200 && max(upper[$0*4], upper[$0*4+1], upper[$0*4+2]) >= 30 }
    // Eroded, so the light anti-aliased rim of an outline does not count as paint.
    let paint: [Bool] = (0..<a.w*a.h).map { i in
      let x = i % a.w, y = i / a.w
      if x < 2 || y < 2 || x >= a.w-2 || y >= a.h-2 { return false }
      for dy in -2...2 { for dx in -2...2 where !lit[(y+dy)*a.w+x+dx] { return false } }
      return true }
    var drop: [Int] = []
    for y in Int(Double(a.h)*0.60)..<a.h { for x in 0..<a.w where upper[(y*a.w+x)*4+3] > 0 {
      var near = false
      for dy in -8...8 where !near { for dx in -8...8 { let nx = x+dx, ny = y+dy; if nx >= 0 && ny >= 0 && nx < a.w && ny < a.h && paint[ny*a.w+nx] { near = true; break } } }
      if !near { drop.append(y*a.w+x) } } }
    for i in drop { for c in 0..<4 { upper[i*4+c] = 0 } }
    // Drop loose crumbs left under the hips.
    var seen = [Bool](repeating: false, count: a.w*a.h)
    for sy in 0..<a.h { for sx in 0..<a.w where !seen[sy*a.w+sx] && upper[(sy*a.w+sx)*4+3] > 0 {
      var st = [(sx,sy)], mem: [(Int,Int)] = []; seen[sy*a.w+sx] = true
      while let (x,y) = st.popLast() { mem.append((x,y))
        for ddy in -1...1 { for ddx in -1...1 { let nx = x+ddx, ny = y+ddy
          if nx >= 0 && ny >= 0 && nx < a.w && ny < a.h && !seen[ny*a.w+nx] && upper[(ny*a.w+nx)*4+3] > 0 { seen[ny*a.w+nx] = true; st.append((nx,ny)) } } } }
      if mem.count < 500 { for (x,y) in mem { for c in 0..<4 { upper[(y*a.w+x)*4+c] = 0 } } } } }
    for y in 0..<a.h { for x in 0..<a.w {
      var legPx: [Int] = [0,0,0,0]
      let bx = x - dx, by = y - dy
      if bx >= 0 && by >= 0 && bx < b.w && by < b.h && standLegs[by*b.w+bx] {
        let i = ((b.y+by)*W+b.x+bx)*4; legPx = (0..<4).map { Int(px[i+$0]) }
        // Carry art has white-soled shoes; the walk art does not.
        if by > Int(Double(b.h)*0.84) && legPx[0] > 150 && legPx[1] > 140 && legPx[2] > 130 { legPx = [70*legPx[3]/255, 48*legPx[3]/255, 38*legPx[3]/255, legPx[3]] }
      }
      let u = (y*a.w+x)*4, ua = Int(upper[u+3]), d = ((a.y+y)*W+a.x+x)*4
      for c in 0..<4 { out[d+c] = UInt8(min(255, Int(upper[u+c]) + legPx[c]*(255-ua)/255)) }
    } }
    // Close hairline slits between the kept hips and the swapped shins with the trouser colour.
    func alpha(_ x: Int, _ y: Int) -> UInt8 { out[((a.y+y)*W+a.x+x)*4+3] }
    var fill: [(Int,Int,Int)] = []
    for x in max(0,lo)..<min(a.w,max(lo,hi)) { for y in (hip-12)..<min(a.h-9, hip+12) where alpha(x,y) < 200 {
      var above = -1, below = -1
      for k in 1...8 { if above < 0 && alpha(x,y-k) >= 200 { above = y-k }; if below < 0 && alpha(x,y+k) >= 200 { below = y+k } }
      if above >= 0 && below >= 0 { fill.append((x,y,above)) } } }
    for (x,y,_) in fill { let d = ((a.y+y)*W+a.x+x)*4; out[d] = 44; out[d+1] = 40; out[d+2] = 40; out[d+3] = 255 }
    // Shave the thin stubs left beside the hips (morphological opening, apron and skin untouched).
    let top = Int(Double(a.h)*0.72), low = Int(Double(a.h)*0.90), r = 4
    var core = [Bool](repeating: false, count: a.w*a.h)
    for y in (top-r)..<min(a.h-r, low+r) { for x in r..<(a.w-r) {
      var solid = true
      for dy in -r...r where solid { for dx in -r...r where alpha(x+dx,y+dy) < 100 { solid = false; break } }
      core[y*a.w+x] = solid } }
    var shave: [(Int,Int)] = []
    for y in top..<low { for x in 0..<a.w where alpha(x,y) > 0 {
      let d = ((a.y+y)*W+a.x+x)*4
      if out[d] > 90 && Int(out[d]) > Int(out[d+1]) + 20 { continue }
      var near = false
      for dy in -(r+1)...(r+1) where !near { for dx in -(r+1)...(r+1) { let nx = x+dx, ny = y+dy; if nx >= 0 && ny >= 0 && nx < a.w && ny < a.h && core[ny*a.w+nx] { near = true; break } } }
      if !near { shave.append((x,y)) } } }
    for (x,y) in shave { let d = ((a.y+y)*W+a.x+x)*4; for c in 0..<4 { out[d+c] = 0 } }
  }
  let image = CGContext(data: &out, width: W, height: H, bitsPerComponent: 8, bytesPerRow: W*4, space: space, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!.makeImage()!
  let dest = CGImageDestinationCreateWithURL(URL(fileURLWithPath: output) as CFURL, "public.png" as CFString, 1, nil)!
  CGImageDestinationAddImage(dest, image, nil); _ = CGImageDestinationFinalize(dest)
  print("wrote \(output)")
}

let folder = "Assets/Art/Street/Resources/"
// Diagonals (cells 4-11) take the standing legs of the diagonal carry poses (16-19) facing the same way.
compose(folder + "street-worker-direction-extension-v1.png", folder + "street-worker-direction-extension-passing-v1.png", hipLine: 0.83, [
    "34,299,226,280:37,1158,180,272",
    "296,299,208,280:37,1158,180,272",
    "557,299,217,280:326,1158,187,269",
    "831,299,223,280:326,1158,187,269",
    "41,588,218,281:567,1158,191,269",
    "290,588,222,281:567,1158,191,269",
    "564,588,217,281:866,1158,186,267",
    "835,588,212,281:866,1158,186,267"])
// Front, back and side strides (cells 1,2 / 5,6 / 9,10) take the legs of the standing pose 0 / 4 / 8.
compose(folder + "street-cocacolero-levels3-5-v1.png", folder + "street-cocacolero-levels3-5-passing-v1.png", hipLine: 0.83, [
    "356,19,234,327:45,15,235,328",
    "672,18,229,329:45,15,235,328",
    "357,360,217,305:52,354,224,308",
    "668,361,212,304:52,354,224,308",
    "371,674,208,284:77,671,163,288",
    "679,675,201,284:77,671,163,288"])
// The first level's server wears a shorter apron, so the hips are cut higher.
compose(folder + "street-cocacolero-v1.png", folder + "street-cocacolero-passing-v1.png", hipLine: 0.72, [
    "402,7,149,289:103,6,165,291",
    "704,8,146,291:103,6,165,291",
    "397,315,154,292:99,315,170,294",
    "702,315,146,294:99,315,170,294",
    "385,630,192,291:114,630,120,294",
    "690,630,185,292:114,630,120,294"])
