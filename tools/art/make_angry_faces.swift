// Angry version of the La Renga and Peregrinación receiving atlases, which have no authored angry art.
// Keeps the open-hands pose ("¿no me viste?") and repaints only eyebrows and mouth; both columns of each pair get it.
// Usage: swift tools/art/make_angry_faces.swift   (from the project root; originals are not modified)
import AppKit

struct Face {
    // Cell-local pixels, top-left origin: eyebrows as (x0, x1, y), mouth as (x0, y0, x1, y1).
    let left: (CGFloat, CGFloat, CGFloat), right: (CGFloat, CGFloat, CGFloat), mouth: (CGFloat, CGFloat, CGFloat, CGFloat)
}

func f(_ lx0: CGFloat, _ lx1: CGFloat, _ ly: CGFloat, _ rx0: CGFloat, _ rx1: CGFloat, _ ry: CGFloat,
       _ mx0: CGFloat, _ my0: CGFloat, _ mx1: CGFloat, _ my1: CGFloat) -> Face {
    Face(left: (lx0, lx1, ly), right: (rx0, rx1, ry), mouth: (mx0, my0, mx1, my1))
}

let laRenga = [
    f(100, 118, 58, 138, 155, 58, 110, 98, 147, 115), f(94, 112, 61, 139, 157, 61, 110, 96, 146, 113),
    f(94, 117, 55, 139, 163, 55, 114, 102, 141, 113), f(97, 114, 53, 141, 157, 53, 111, 92, 149, 110),
    f(96, 117, 59, 139, 159, 59, 110, 96, 147, 114), f(96, 117, 56, 141, 160, 56, 110, 95, 147, 112),
    f(97, 114, 52, 141, 159, 52, 111, 91, 149, 105), f(98, 118, 54, 139, 158, 54, 110, 91, 147, 108),
    f(92, 116, 37, 139, 164, 37, 109, 83, 148, 103), f(100, 118, 59, 146, 164, 59, 115, 95, 153, 113),
    f(93, 113, 57, 138, 158, 57, 110, 95, 147, 113), f(96, 113, 58, 141, 159, 58, 111, 96, 148, 113),
]
let peregrinacion = [
    f(94, 117, 51, 139, 159, 51, 111, 95, 147, 111), f(99, 118, 60, 138, 156, 60, 111, 98, 146, 113),
    f(93, 114, 54, 134, 154, 54, 113, 102, 137, 112), f(101, 117, 62, 141, 157, 62, 111, 102, 148, 119),
    f(96, 117, 57, 141, 159, 57, 110, 100, 147, 116), f(95, 114, 60, 141, 161, 60, 109, 105, 143, 119),
    f(97, 118, 54, 141, 159, 54, 113, 95, 147, 110), f(97, 118, 49, 139, 159, 49, 109, 93, 146, 105),
    f(98, 119, 55, 141, 159, 55, 113, 95, 147, 110), f(97, 117, 50, 141, 159, 50, 111, 91, 148, 108),
    f(98, 117, 55, 139, 157, 55, 113, 94, 147, 110), f(98, 116, 51, 141, 158, 51, 111, 90, 147, 108),
]

func build(_ source: String, _ target: String, _ faces: [Face]) {
    let folder = "Assets/Art/Street/Resources/"
    let image = NSBitmapImageRep(data: try! Data(contentsOf: URL(fileURLWithPath: folder + source)))!.cgImage!
    let width = image.width, height = image.height, cell = 256
    precondition(width == cell * 6 && height == cell * 4)
    let context = CGContext(data: nil, width: width, height: height, bitsPerComponent: 8, bytesPerRow: width * 4,
        space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    context.draw(image, in: CGRect(x: 0, y: 0, width: width, height: height))
    let pixels = context.data!.bindMemory(to: UInt8.self, capacity: width * height * 4)
    context.translateBy(x: 0, y: CGFloat(height))
    context.scaleBy(x: 1, y: -1) // Top-left origin from here on, same as the memory rows.

    func read(_ x: Int, _ y: Int) -> [CGFloat] { (0..<3).map { CGFloat(pixels[(y * width + x) * 4 + $0]) } }
    func luminance(_ c: [CGFloat]) -> CGFloat { c[0] * 0.3 + c[1] * 0.59 + c[2] * 0.11 }
    func color(_ c: [CGFloat]) -> CGColor { CGColor(srgbRed: c[0] / 255, green: c[1] / 255, blue: c[2] / 255, alpha: 1) }
    // Median of a small patch, so one outline pixel never becomes the fill.
    func sample(_ x: Int, _ y: Int) -> [CGFloat] {
        var patch: [[CGFloat]] = []
        for dy in -1...1 { for dx in -1...1 { patch.append(read(x + dx, y + dy)) } }
        return patch.sorted { luminance($0) < luminance($1) }[4]
    }
    // Repaints an ellipse with a vertical blend of what surrounds it, feathered at the rim.
    func erase(_ rect: CGRect, top: (Int) -> [CGFloat], bottom: (Int) -> [CGFloat]) {
        for x in Int(rect.minX)...Int(rect.maxX) {
            let a = top(x), b = bottom(x)
            for y in Int(rect.minY)...Int(rect.maxY) {
                let dx = (CGFloat(x) - rect.midX) / (rect.width * 0.5), dy = (CGFloat(y) - rect.midY) / (rect.height * 0.5)
                let distance = (dx * dx + dy * dy).squareRoot()
                if distance >= 1 { continue }
                let cover = min(1, (1 - distance) / 0.18), t = (CGFloat(y) - rect.minY) / rect.height
                let i = (y * width + x) * 4
                for k in 0..<3 {
                    let fill = a[k] + (b[k] - a[k]) * t
                    pixels[i + k] = UInt8(max(0, min(255, CGFloat(pixels[i + k]) * (1 - cover) + fill * cover)))
                }
            }
        }
    }
    let ink = CGColor(srgbRed: 0.10, green: 0.05, blue: 0.04, alpha: 1)

    for (variant, face) in faces.enumerated() {
        let ox = CGFloat(variant % 3 * 2 * cell), oy = CGFloat(variant / 3 * cell)

        for (brow, isLeft) in [(face.left, true), (face.right, false)] {
            let x0 = brow.0 + ox, x1 = brow.1 + ox, y = brow.2 + oy
            // Brow colour: the darkest-but-not-outline tone at its centre (gray for the older supporters).
            var tones: [[CGFloat]] = []
            for dy in -3...3 { tones.append(read(Int((x0 + x1) / 2), Int(y) + dy)) }
            tones.sort { luminance($0) < luminance($1) }
            let tone = tones[2]
            let skin = sample(Int((x0 + x1) / 2), Int(y) + 8)
            erase(CGRect(x: x0 - 6, y: y - 9, width: x1 - x0 + 12, height: 16), top: { _ in skin }, bottom: { _ in skin })
            let outer = CGPoint(x: isLeft ? x0 - 1 : x1 + 1, y: y - 6)
            let inner = CGPoint(x: isLeft ? x1 + 2 : x0 - 2, y: y + 6)
            context.setLineCap(.round)
            context.setStrokeColor(ink)
            context.setLineWidth(8)
            context.strokeLineSegments(between: [outer, inner])
            if luminance(tone) > 70 {
                context.setStrokeColor(color(tone))
                context.setLineWidth(4.5)
                context.strokeLineSegments(between: [outer, inner])
            }
        }

        let m = CGRect(x: face.mouth.0 + ox, y: face.mouth.1 + oy,
            width: face.mouth.2 - face.mouth.0, height: face.mouth.3 - face.mouth.1)
        let hole = m.insetBy(dx: -7, dy: -6)
        let above = Int(m.minY) - 9, below = Int(m.maxY) + 6
        erase(hole, top: { _ in sample(Int(m.midX) - Int(m.width * 0.5) - 5, above + 4) },
              bottom: { _ in sample(Int(m.midX), below) })

        // Shouting frown: round on top, nearly flat below, upper teeth and tongue inside.
        let shout = CGRect(x: m.midX - m.width * 0.40, y: m.minY + m.height * 0.10,
            width: m.width * 0.80, height: m.height * 0.86)
        let path = CGMutablePath()
        path.move(to: CGPoint(x: shout.minX, y: shout.maxY))
        path.addCurve(to: CGPoint(x: shout.maxX, y: shout.maxY),
            control1: CGPoint(x: shout.minX + shout.width * 0.02, y: shout.minY - shout.height * 0.33),
            control2: CGPoint(x: shout.maxX - shout.width * 0.02, y: shout.minY - shout.height * 0.33))
        path.addQuadCurve(to: CGPoint(x: shout.minX, y: shout.maxY),
            control: CGPoint(x: shout.midX, y: shout.maxY - shout.height * 0.24))
        context.saveGState()
        context.addPath(path)
        context.clip()
        context.setFillColor(CGColor(srgbRed: 0.42, green: 0.07, blue: 0.06, alpha: 1))
        context.fill(shout.insetBy(dx: -4, dy: -4))
        context.setFillColor(CGColor(srgbRed: 0.98, green: 0.96, blue: 0.93, alpha: 1))
        context.fill(CGRect(x: shout.minX, y: shout.minY - 4, width: shout.width, height: shout.height * 0.30 + 4))
        context.setFillColor(CGColor(srgbRed: 0.87, green: 0.34, blue: 0.33, alpha: 1))
        context.fillEllipse(in: CGRect(x: shout.midX - shout.width * 0.27, y: shout.maxY - shout.height * 0.42,
            width: shout.width * 0.54, height: shout.height * 0.5))
        context.restoreGState()
        context.addPath(path)
        context.setStrokeColor(ink)
        context.setLineWidth(3.5)
        context.setLineJoin(.round)
        context.strokePath()

        // The second pose of the pair is the same angry one, so no frame of this atlas smiles.
        let angry = context.makeImage()!.cropping(to: CGRect(x: ox, y: oy, width: CGFloat(cell), height: CGFloat(cell)))!
        context.saveGState()
        context.translateBy(x: ox + CGFloat(cell), y: oy + CGFloat(cell))
        context.scaleBy(x: 1, y: -1)
        context.clear(CGRect(x: 0, y: 0, width: cell, height: cell))
        context.draw(angry, in: CGRect(x: 0, y: 0, width: cell, height: cell))
        context.restoreGState()
    }

    let result = NSBitmapImageRep(cgImage: context.makeImage()!)
    try! result.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: folder + target))
    print("wrote " + target)
}

build("street-larenga-fans-front-v1.png", "street-larenga-fans-angry-v1.png", laRenga)
build("street-peregrinacion-fans-front-v1.png", "street-peregrinacion-fans-angry-v1.png", peregrinacion)
