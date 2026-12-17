// Removes the three controls painted into the hub master (settings gear, speaker and the cut "…GURA" account pill).
// The game draws real buttons instead. Run once against the original art:
//   swift tools/art/hub-remove-painted-controls.swift <in.png> <out.png>
// Only the masked pixels change: each hole is rebuilt from matching patches of the surrounding art.
import AppKit

let args = CommandLine.arguments
guard args.count == 3, let rep = NSBitmapImageRep(data: try Data(contentsOf: URL(fileURLWithPath: args[1]))),
      rep.pixelsWide == 841, rep.pixelsHigh == 1870, let data = rep.bitmapData else {
    fatalError("usage: <841x1870 in.png> <out.png>")
}
let width = rep.pixelsWide, height = rep.pixelsHigh, step = rep.bitsPerPixel / 8, stride = rep.bytesPerRow

// Art coordinates, origin top-left.
func inEllipse(_ x: Int, _ y: Int, _ cx: Double, _ cy: Double, _ rx: Double, _ ry: Double) -> Bool {
    let dx = (Double(x) - cx) / rx, dy = (Double(y) - cy) / ry
    return dx * dx + dy * dy <= 1
}
func inGear(_ x: Int, _ y: Int) -> Bool { inEllipse(x, y, 22.8, 141.2, 19.0, 18.5) }
func inSpeaker(_ x: Int, _ y: Int) -> Bool { inEllipse(x, y, 731.7, 108.2, 18.5, 19.0) }
func inPill(_ x: Int, _ y: Int) -> Bool { x >= 750 && x <= 829 && y >= 8 && y <= 36 }

var hole = [Bool](repeating: false, count: width * height)
for y in 0..<180 { for x in 0..<width where inGear(x, y) || inSpeaker(x, y) || inPill(x, y) { hole[y * width + x] = true } }
let painted = hole

func color(_ x: Int, _ y: Int, _ c: Int) -> Int { Int(data[y * stride + x * step + c]) }
func setColor(_ x: Int, _ y: Int, _ c: Int, _ v: Int) { data[y * stride + x * step + c] = UInt8(max(0, min(255, v))) }

// The speaker sits on a smooth sky: diffuse the surrounding colour into the hole.
var sky: [(Int, Int)] = []
for y in 80..<140 { for x in 700..<765 where inSpeaker(x, y) { sky.append((x, y)) } }
for c in 0..<3 {
    var value: [Int: Double] = [:]
    for (x, y) in sky { value[y * width + x] = Double(color(700, y, c)) }
    for _ in 0..<600 {
        for (x, y) in sky {
            var sum = 0.0
            for (nx, ny) in [(x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)] {
                sum += value[ny * width + nx] ?? Double(color(nx, ny, c))
            }
            value[y * width + x] = sum / 4
        }
    }
    for (x, y) in sky { setColor(x, y, c, Int(value[y * width + x]!.rounded())) }
}
for (x, y) in sky { hole[y * width + x] = false }

// Trunk and foliage: exemplar patch filling, strongest edges first.
let half = 4, window = 90
var confidence = hole.map { $0 ? 0.0 : 1.0 }
func known(_ x: Int, _ y: Int) -> Bool { x >= 0 && y >= 0 && x < width && y < height && !hole[y * width + x] }
func luma(_ x: Int, _ y: Int) -> Double { Double(color(x, y, 0) * 3 + color(x, y, 1) * 6 + color(x, y, 2)) / 10 }

while true {
    var best = (priority: -1.0, x: 0, y: 0, confidence: 0.0)
    for y in 0..<200 { for x in 0..<width where hole[y * width + x] {
        guard known(x - 1, y) || known(x + 1, y) || known(x, y - 1) || known(x, y + 1) else { continue }
        var trust = 0.0, gradient = (0.0, 0.0)
        for dy in -half...half { for dx in -half...half {
            let px = x + dx, py = y + dy
            guard known(px, py) else { continue }
            trust += confidence[py * width + px]
            if known(px - 1, py) && known(px + 1, py) && known(px, py - 1) && known(px, py + 1) {
                let gx = luma(px + 1, py) - luma(px - 1, py), gy = luma(px, py + 1) - luma(px, py - 1)
                if gx * gx + gy * gy > gradient.0 * gradient.0 + gradient.1 * gradient.1 { gradient = (gx, gy) }
            }
        } }
        trust /= Double((2 * half + 1) * (2 * half + 1))
        let nx = (known(x + 1, y) ? 0.0 : 1.0) - (known(x - 1, y) ? 0.0 : 1.0)
        let ny = (known(x, y + 1) ? 0.0 : 1.0) - (known(x, y - 1) ? 0.0 : 1.0)
        let length = max(1.0, (nx * nx + ny * ny).squareRoot())
        let edge = abs(-gradient.1 * nx + gradient.0 * ny) / length / 255
        let priority = trust * (edge + 0.02)
        if priority > best.priority { best = (priority, x, y, trust) }
    } }
    if best.priority < 0 { break }

    let (tx, ty) = (best.x, best.y)
    var source = (score: Int.max, x: -1, y: -1)
    for sy in max(half, ty - window)...min(height - 1 - half, ty + window) {
        search: for sx in max(half, tx - window)...min(width - 1 - half, tx + window) {
            var score = 0
            for dy in -half...half { for dx in -half...half {
                if painted[(sy + dy) * width + sx + dx] { continue search }
                if !known(tx + dx, ty + dy) { continue }
                for c in 0..<3 {
                    let d = color(tx + dx, ty + dy, c) - color(sx + dx, sy + dy, c)
                    score += d * d
                }
                if score >= source.score { continue search }
            } }
            // Break ties toward the closest patch.
            if score < source.score { source = (score, sx, sy) }
        }
    }
    guard source.x >= 0 else { fatalError("no source patch") }
    for dy in -half...half { for dx in -half...half {
        let px = tx + dx, py = ty + dy
        guard px >= 0, py >= 0, px < width, py < height, hole[py * width + px] else { continue }
        for c in 0..<3 { setColor(px, py, c, color(source.x + dx, source.y + dy, c)) }
        hole[py * width + px] = false
        confidence[py * width + px] = best.confidence
    } }
}

guard let png = rep.representation(using: .png, properties: [:]) else { fatalError("encode") }
try png.write(to: URL(fileURLWithPath: args[2]))
print("painted controls removed:", painted.filter { $0 }.count, "pixels")
