// Draws the original icons of the Ayuda index (2026-12-14) into one 1024x512 atlas of 256 px cells:
// row 0: gamepad, stadium, market cart, trophy; row 1: medal, light bulb, (empty), (empty).
// Run from the project root: swift tools/art/help-icons.swift
import Foundation
import CoreGraphics
import ImageIO
import UniformTypeIdentifiers

let out = "Assets/Art/Street/Resources/street-help-icons-v1.png"
let space = CGColorSpaceCreateDeviceRGB()
let c = CGContext(data: nil, width: 1024, height: 512, bitsPerComponent: 8, bytesPerRow: 0, space: space,
                  bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
c.translateBy(x: 0, y: 512); c.scaleBy(x: 1, y: -1) // top-left origin
c.setLineJoin(.round); c.setLineCap(.round)

func rgb(_ r: Int, _ g: Int, _ b: Int, _ a: CGFloat = 1) -> CGColor { CGColor(colorSpace: space, components: [CGFloat(r)/255, CGFloat(g)/255, CGFloat(b)/255, a])! }
let ink = rgb(52, 28, 14), white = rgb(255, 255, 255)
let gold = rgb(255, 205, 52), goldDark = rgb(226, 150, 14), goldLight = rgb(255, 240, 160)

/// Fills a path and gives it the thick dark outline every icon shares.
func shape(_ p: CGPath, _ fill: CGColor, line: CGFloat = 11) {
  c.addPath(p); c.setFillColor(fill); c.fillPath()
  if line > 0 { c.addPath(p); c.setStrokeColor(ink); c.setLineWidth(line); c.strokePath() } }
func rounded(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat, _ r: CGFloat) -> CGPath {
  CGPath(roundedRect: CGRect(x: x, y: y, width: w, height: h), cornerWidth: r, cornerHeight: r, transform: nil) }
func oval(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat) -> CGPath { CGPath(ellipseIn: CGRect(x: x, y: y, width: w, height: h), transform: nil) }
func path(_ build: (CGMutablePath) -> Void) -> CGPath { let p = CGMutablePath(); build(p); return p }
func pt(_ x: CGFloat, _ y: CGFloat) -> CGPoint { CGPoint(x: x, y: y) }
func stroke(_ p: CGPath, _ color: CGColor, _ width: CGFloat) { c.addPath(p); c.setStrokeColor(color); c.setLineWidth(width); c.strokePath() }
func star(_ cx: CGFloat, _ cy: CGFloat, _ radius: CGFloat) -> CGPath {
  path { p in
    for i in 0..<10 {
      let a = -CGFloat.pi/2 + CGFloat(i) * .pi/5, d = i % 2 == 0 ? radius : radius * 0.46
      let q = pt(cx + cos(a) * d, cy + sin(a) * d)
      if i == 0 { p.move(to: q) } else { p.addLine(to: q) } }
    p.closeSubpath() } }
func cell(_ column: CGFloat, _ row: CGFloat, _ draw: () -> Void) { c.saveGState(); c.translateBy(x: column * 256, y: row * 256); draw(); c.restoreGState() }

// Gamepad
cell(0, 0) {
  let body = path { p in
    p.move(to: pt(70, 66)); p.addCurve(to: pt(186, 66), control1: pt(104, 56), control2: pt(152, 56))
    p.addCurve(to: pt(236, 182), control1: pt(228, 74), control2: pt(246, 134))
    p.addCurve(to: pt(176, 174), control1: pt(228, 216), control2: pt(196, 206))
    p.addCurve(to: pt(80, 174), control1: pt(148, 160), control2: pt(108, 160))
    p.addCurve(to: pt(20, 182), control1: pt(60, 206), control2: pt(28, 216))
    p.addCurve(to: pt(70, 66), control1: pt(10, 134), control2: pt(28, 74))
    p.closeSubpath() }
  shape(body, rgb(70, 74, 92), line: 12)
  stroke(path { p in p.move(to: pt(62, 82)); p.addCurve(to: pt(194, 82), control1: pt(100, 68), control2: pt(156, 68)) }, rgb(150, 156, 180), 9)
  shape(path { p in
    p.addLines(between: [pt(66, 94), pt(88, 94), pt(88, 112), pt(106, 112), pt(106, 134), pt(88, 134), pt(88, 152),
                         pt(66, 152), pt(66, 134), pt(48, 134), pt(48, 112), pt(66, 112)]); p.closeSubpath() }, white, line: 8)
  shape(oval(166, 90, 28, 28), rgb(255, 206, 60), line: 7); shape(oval(192, 112, 28, 28), rgb(240, 80, 72), line: 7)
  shape(oval(140, 112, 28, 28), rgb(64, 160, 244), line: 7); shape(oval(166, 134, 28, 28), rgb(94, 190, 60), line: 7)
}
// Stadium seen from above: stands, pitch and two floodlights
cell(1, 0) {
  for x in [CGFloat(42), 214] {
    stroke(path { p in p.move(to: pt(x, 132)); p.addLine(to: pt(x, 50)) }, ink, 16)
    shape(rounded(x - 28, 22, 56, 36, 8), rgb(196, 204, 220), line: 9)
    for dx in [CGFloat(-13), 0, 13] { c.setFillColor(goldLight); c.fillEllipse(in: CGRect(x: x + dx - 5, y: 35, width: 10, height: 10)) } }
  shape(path { p in
    p.move(to: pt(18, 132)); p.addLine(to: pt(18, 168)); p.addCurve(to: pt(238, 168), control1: pt(18, 250), control2: pt(238, 250))
    p.addLine(to: pt(238, 132)); p.closeSubpath() }, rgb(154, 160, 176), line: 12)
  for x in stride(from: CGFloat(52), through: 204, by: 30) { stroke(path { p in p.move(to: pt(x, 184)); p.addLine(to: pt(x, 212)) }, rgb(96, 102, 120), 9) }
  shape(oval(18, 78, 220, 112), rgb(222, 72, 60), line: 12)
  shape(oval(48, 96, 160, 76), rgb(84, 176, 60), line: 8)
  stroke(oval(108, 116, 40, 36), white, 5); stroke(path { p in p.move(to: pt(128, 100)); p.addLine(to: pt(128, 168)) }, white, 5)
}
// Market cart full of goods
cell(2, 0) {
  shape(rounded(92, 46, 34, 70, 10), rgb(214, 62, 52), line: 9); shape(rounded(100, 28, 18, 24, 5), rgb(214, 62, 52), line: 8)
  shape(oval(122, 60, 66, 54), rgb(230, 160, 70), line: 9); shape(rounded(174, 50, 32, 66, 9), rgb(94, 180, 70), line: 9)
  let basket = path { p in p.addLines(between: [pt(56, 92), pt(232, 92), pt(206, 170), pt(82, 170)]); p.closeSubpath() }
  shape(basket, rgb(200, 212, 230), line: 12)
  c.saveGState(); c.addPath(basket); c.clip()
  for x in stride(from: CGFloat(86), through: 206, by: 30) { stroke(path { p in p.move(to: pt(x, 92)); p.addLine(to: pt(x, 170)) }, rgb(104, 118, 146), 7) }
  stroke(path { p in p.move(to: pt(56, 130)); p.addLine(to: pt(232, 130)) }, rgb(104, 118, 146), 7)
  c.restoreGState()
  stroke(basket, ink, 12)
  stroke(path { p in p.move(to: pt(18, 56)); p.addLine(to: pt(48, 56)); p.addLine(to: pt(86, 194)); p.addLine(to: pt(208, 194)) }, ink, 16)
  shape(oval(84, 196, 36, 36), rgb(80, 84, 100), line: 10); shape(oval(174, 196, 36, 36), rgb(80, 84, 100), line: 10)
}
// Trophy
cell(3, 0) {
  for x in [CGFloat(36), 172] { stroke(oval(x, 54, 48, 66), ink, 26); stroke(oval(x, 54, 48, 66), gold, 10) }
  shape(rounded(112, 138, 32, 54, 6), goldDark)
  shape(rounded(78, 182, 100, 24, 8), gold)
  shape(rounded(62, 204, 132, 30, 8), rgb(150, 92, 44))
  shape(path { p in
    p.move(to: pt(62, 30)); p.addLine(to: pt(194, 30)); p.addCurve(to: pt(128, 152), control1: pt(196, 104), control2: pt(168, 150))
    p.addCurve(to: pt(62, 30), control1: pt(88, 150), control2: pt(60, 104)); p.closeSubpath() }, gold, line: 12)
  stroke(path { p in p.move(to: pt(86, 48)); p.addCurve(to: pt(104, 116), control1: pt(84, 74), control2: pt(88, 98)) }, goldLight, 13)
  shape(star(134, 78, 32), white, line: 7)
}
// Medal with its ribbon
cell(0, 1) {
  shape(path { p in p.addLines(between: [pt(56, 18), pt(116, 18), pt(152, 112), pt(100, 128)]); p.closeSubpath() }, rgb(64, 150, 240))
  shape(path { p in p.addLines(between: [pt(200, 18), pt(140, 18), pt(104, 112), pt(156, 128)]); p.closeSubpath() }, rgb(232, 70, 64))
  shape(oval(56, 90, 144, 144), gold, line: 12)
  shape(oval(76, 110, 104, 104), goldDark, line: 7)
  shape(star(128, 163, 44), goldLight, line: 7)
}
// Light bulb
cell(1, 1) {
  for (a, b) in [(pt(30, 92), pt(52, 98)), (pt(50, 32), pt(68, 50)), (pt(128, 8), pt(128, 30)), (pt(206, 32), pt(188, 50)), (pt(226, 92), pt(204, 98))] {
    stroke(path { p in p.move(to: a); p.addLine(to: b) }, ink, 20); stroke(path { p in p.move(to: a); p.addLine(to: b) }, gold, 8) }
  shape(rounded(100, 160, 56, 62, 10), rgb(178, 186, 204))
  for y in [CGFloat(180), 200] { stroke(path { p in p.move(to: pt(102, y)); p.addLine(to: pt(154, y)) }, ink, 8) }
  shape(rounded(112, 220, 32, 20, 8), rgb(90, 96, 116), line: 9)
  shape(path { p in
    p.move(to: pt(98, 166)); p.addCurve(to: pt(62, 98), control1: pt(98, 140), control2: pt(62, 132))
    p.addCurve(to: pt(128, 40), control1: pt(62, 62), control2: pt(92, 40))
    p.addCurve(to: pt(194, 98), control1: pt(164, 40), control2: pt(194, 62))
    p.addCurve(to: pt(158, 166), control1: pt(194, 132), control2: pt(158, 140))
    p.closeSubpath() }, rgb(255, 224, 70), line: 12)
  stroke(path { p in p.move(to: pt(86, 96)); p.addCurve(to: pt(118, 62), control1: pt(88, 78), control2: pt(100, 66)) }, white, 12)
  stroke(path { p in p.addLines(between: [pt(108, 164), pt(104, 116), pt(120, 130), pt(136, 112), pt(148, 126), pt(148, 164)]) }, goldDark, 8)
}

let destination = CGImageDestinationCreateWithURL(URL(fileURLWithPath: out) as CFURL, UTType.png.identifier as CFString, 1, nil)!
CGImageDestinationAddImage(destination, c.makeImage()!, nil)
guard CGImageDestinationFinalize(destination) else { fatalError("could not write " + out) }
print(out)
