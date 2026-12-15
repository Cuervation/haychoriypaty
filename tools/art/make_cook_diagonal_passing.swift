// Derives the in-between step of the cook's diagonal walk (2026-12-14). The authored diagonal sheet has two drawings per
// direction with the SAME foot forward, so alternating them only swung the arms and the cook seemed to skate. This
// composes a third one, "both feet under the hips": head, arms, apron and seat stay from the stride; below the apron the
// legs are redrawn short, ending in the shoes the same character already has standing and facing that diagonal.
// Output keeps the source layout, so the game uses the same pose rectangles. No AI service involved.
//
// Re-run from the repository root:  swift tools/art/make_cook_diagonal_passing.swift
import Foundation
import CoreGraphics
import ImageIO
import UniformTypeIdentifiers

let folder = "Assets/Art/Street/Resources/"
let space = CGColorSpaceCreateDeviceRGB()
func load(_ name: String) -> CGImage {
  CGImageSourceCreateImageAtIndex(CGImageSourceCreateWithURL(URL(fileURLWithPath: folder + name) as CFURL, nil)!, 0, nil)!
}
let stride = load("street-parrillero-diagonal-v1.png"), standing = load("street-worker-direction-extension-v1.png")

struct Cell {
  let x, y, w, h: Int                  // StreetView.ParrilleroDiagonalPoses
  let hem: [(Int, Int)]                // the stride is kept above this line (cell pixels, top-left origin)
  let hip: CGFloat                     // where the legs gather
  let seat: (CGFloat, CGFloat)         // how far the trousers reach behind the apron, left and right
  let stand: (Int, Int, Int, Int)      // standing diagonal cell of the extension atlas (StreetWorkerProjection.ExtensionBounds)
  let shoes: [[(Int, Int)]]            // top outline of each shoe in that cell, left then right: what is under it is kept
}
// Standing cells: 0 front facing down-right, 2 rear up-left, 3 rear up-right. Stride cells 0-1 are mirrored by the game.
let frontStand = (28, 11, 206, 279), rearLeftStand = (562, 11, 213, 277), rearRightStand = (848, 11, 209, 277)
let frontShoes = [[(38, 262), (41, 250), (50, 243), (64, 239), (84, 239), (98, 243), (110, 250)],
                  [(126, 266), (130, 254), (142, 248), (160, 246), (180, 248), (192, 254), (201, 266)]]
let rearLeftShoes = [[(50, 270), (56, 254), (68, 247), (90, 245), (114, 249), (130, 256), (138, 268)],
                     [(139, 252), (146, 243), (160, 240), (178, 241), (190, 246), (198, 256)]]
let rearRightShoes = [[(2, 262), (8, 248), (20, 241), (42, 241), (60, 246), (72, 256)],
                      [(74, 268), (80, 252), (94, 246), (116, 245), (136, 249), (148, 256), (154, 268)]]
let cells = [
  Cell(x: 8, y: 20, w: 363, h: 485, hem: [(0,362),(75,366),(110,372),(137,384),(200,379),(240,369),(290,347),(362,328)], hip: 190, seat: (62,280), stand: frontStand, shoes: frontShoes),
  Cell(x: 436, y: 21, w: 325, h: 484, hem: [(0,355),(60,362),(100,366),(113,382),(150,378),(200,378),(240,367),(290,347),(324,334)], hip: 172, seat: (38,262), stand: frontStand, shoes: frontShoes),
  Cell(x: 835, y: 25, w: 285, h: 479, hem: [(0,358),(55,362),(70,379),(150,383),(200,373),(240,361),(284,344)], hip: 160, seat: (20,245), stand: frontStand, shoes: frontShoes),
  Cell(x: 1221, y: 25, w: 300, h: 475, hem: [(0,350),(55,356),(68,376),(130,385),(180,377),(230,361),(299,338)], hip: 165, seat: (14,262), stand: frontStand, shoes: frontShoes),
  Cell(x: 16, y: 523, w: 356, h: 475, hem: [(0,362),(90,362),(140,370),(150,356),(280,348),(355,345)], hip: 205, seat: (100,285), stand: rearLeftStand, shoes: rearLeftShoes),
  Cell(x: 424, y: 523, w: 336, h: 476, hem: [(0,358),(65,356),(135,362),(145,350),(280,345),(335,340)], hip: 195, seat: (98,282), stand: rearLeftStand, shoes: rearLeftShoes),
  Cell(x: 820, y: 523, w: 322, h: 477, hem: [(0,345),(60,340),(180,350),(195,362),(250,354),(256,338),(321,338)], hip: 150, seat: (62,252), stand: rearRightStand, shoes: rearRightShoes),
  Cell(x: 1181, y: 519, w: 342, h: 481, hem: [(0,345),(60,346),(190,358),(205,370),(256,362),(267,352),(272,336),(341,336)], hip: 165, seat: (72,262), stand: rearRightStand, shoes: rearRightShoes),
]
let shoeScale: CGFloat = 1.42
let ink = CGColor(colorSpace: space, components: [0.05, 0.04, 0.04, 1])!
let trousers = CGColor(colorSpace: space, components: [0.19, 0.15, 0.15, 1])!

func context(_ w: Int, _ h: Int, _ data: UnsafeMutableRawPointer? = nil) -> CGContext {
  CGContext(data: data, width: w, height: h, bitsPerComponent: 8, bytesPerRow: w * 4, space: space,
            bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
}
/// A cell of an atlas with only the pixels `keep` accepts (top-left coordinates).
func cut(_ image: CGImage, _ x: Int, _ y: Int, _ w: Int, _ h: Int, keep: (Int, Int) -> Bool) -> CGImage {
  var px = [UInt8](repeating: 0, count: w * h * 4)
  context(w, h, &px).draw(image.cropping(to: CGRect(x: x, y: y, width: w, height: h))!, in: CGRect(x: 0, y: 0, width: w, height: h))
  for yy in 0..<h { for xx in 0..<w where !keep(xx, yy) { for c in 0..<4 { px[(yy * w + xx) * 4 + c] = 0 } } }
  return context(w, h, &px).makeImage()!
}
func line(_ points: [(Int, Int)], _ x: Int) -> Int {
  if x <= points[0].0 { return points[0].1 }
  for i in 1..<points.count where x <= points[i].0 {
    let a = points[i - 1], b = points[i]
    return a.1 + (b.1 - a.1) * (x - a.0) / max(1, b.0 - a.0)
  }
  return points.last!.1
}

var atlas = [UInt8](repeating: 0, count: stride.width * stride.height * 4)
let sheet = context(stride.width, stride.height, &atlas)
sheet.draw(stride, in: CGRect(x: 0, y: 0, width: stride.width, height: stride.height))

for cell in cells {
  var legsPixels = [UInt8](repeating: 0, count: cell.w * cell.h * 4), upperPixels = legsPixels
  let legs = context(cell.w, cell.h, &legsPixels), c = context(cell.w, cell.h)
  for target in [legs, c] { target.translateBy(x: 0, y: CGFloat(cell.h)); target.scaleBy(x: 1, y: -1); target.setLineJoin(.round) } // top-left coordinates
  func draw(_ image: CGImage, _ rect: CGRect, in target: CGContext) {
    target.saveGState(); target.translateBy(x: rect.minX, y: rect.maxY); target.scaleBy(x: 1, y: -1)
    target.draw(image, in: CGRect(origin: .zero, size: rect.size)); target.restoreGState()
  }
  // Shoes of the standing figure, soles on the same ground line as the stride's leading foot.
  let (sx, sy, sw, sh) = cell.stand
  let minX = cell.shoes[0].first!.0, maxX = cell.shoes[1].last!.0
  let left = cell.hip - CGFloat(minX + maxX) / 2 * shoeScale
  let top = CGFloat(cell.h - 2) - CGFloat(sh) * shoeScale
  for outline in cell.shoes {
    let shoe = cut(standing, sx, sy, sw, sh) { x, y in x >= outline.first!.0 && x <= outline.last!.0 && y >= line(outline, x) }
    draw(shoe, CGRect(x: left, y: top, width: CGFloat(sw) * shoeScale, height: CGFloat(sh) * shoeScale), in: legs)
  }
  // Short trouser legs from behind the apron, their cuffs over each shoe.
  let knee = CGFloat(line(cell.hem, Int(cell.hip))) - 34
  for (index, outline) in cell.shoes.enumerated() {
    let side: CGFloat = index == 0 ? -1 : 1
    let x0 = outline.first!.0, x1 = outline.last!.0, mid = (x0 + x1) / 2
    let at = left + CGFloat(mid) * shoeScale, half = CGFloat(x1 - x0) * shoeScale * 0.37
    let ankle = top + CGFloat(line(outline, mid)) * shoeScale + 4
    let outer = index == 0 ? cell.seat.0 : cell.seat.1, outerTop = CGFloat(line(cell.hem, Int(outer))) - 16
    let path = CGMutablePath()
    path.move(to: CGPoint(x: cell.hip + side * 3, y: knee))
    path.addLine(to: CGPoint(x: outer, y: outerTop))
    path.addCurve(to: CGPoint(x: at + side * half, y: ankle), control1: CGPoint(x: outer + side * 6, y: (outerTop + ankle) / 2),
                  control2: CGPoint(x: at + side * half * 1.12, y: ankle - 26))
    path.addQuadCurve(to: CGPoint(x: at - side * half, y: ankle), control: CGPoint(x: at, y: ankle + 16))
    path.addCurve(to: CGPoint(x: cell.hip + side * 3, y: knee), control1: CGPoint(x: at - side * half, y: ankle - 26),
                  control2: CGPoint(x: cell.hip + side * 4, y: (knee + ankle) / 2))
    path.closeSubpath()
    legs.addPath(path); legs.setFillColor(trousers); legs.fillPath()
    legs.addPath(path); legs.setStrokeColor(ink); legs.setLineWidth(9); legs.strokePath()
  }
  let upper = cut(stride, cell.x, cell.y, cell.w, cell.h) { x, y in y <= line(cell.hem, x) }
  context(cell.w, cell.h, &upperPixels).draw(upper, in: CGRect(x: 0, y: 0, width: cell.w, height: cell.h))
  draw(legs.makeImage()!, CGRect(x: 0, y: 0, width: CGFloat(cell.w), height: CGFloat(cell.h)), in: c)
  draw(upper, CGRect(x: 0, y: 0, width: CGFloat(cell.w), height: CGFloat(cell.h)), in: c)
  // Ink the cut wherever it is left against the background.
  c.setFillColor(ink)
  for x in 0..<cell.w {
    let y = line(cell.hem, x)
    if y > 1 && y + 6 < cell.h && upperPixels[((y - 1) * cell.w + x) * 4 + 3] > 120 && legsPixels[((y + 6) * cell.w + x) * 4 + 3] < 40 {
      c.fillEllipse(in: CGRect(x: CGFloat(x) - 4, y: CGFloat(y) - 5, width: 9, height: 9))
    }
  }

  // Replace the cell in the atlas.
  let rect = CGRect(x: cell.x, y: stride.height - cell.y - cell.h, width: cell.w, height: cell.h)
  sheet.clear(rect); sheet.draw(c.makeImage()!, in: rect)
}

let out = folder + "street-parrillero-diagonal-passing-v1.png"
let destination = CGImageDestinationCreateWithURL(URL(fileURLWithPath: out) as CFURL, UTType.png.identifier as CFString, 1, nil)!
CGImageDestinationAddImage(destination, sheet.makeImage()!, nil)
guard CGImageDestinationFinalize(destination) else { fatalError("could not write " + out) }
print(out)
