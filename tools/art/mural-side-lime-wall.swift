// Whitewashed ("a la cal") brick walls that flank a fit-whole mural on wide screens.
// Original procedural art. Usage (from the repo root):
//   swift tools/art/mural-side-lime-wall.swift Assets/Art/Street/Resources
import AppKit

let out = CommandLine.arguments[1]
let S = 887
struct RNG: RandomNumberGenerator {
    var s: UInt64
    mutating func next() -> UInt64 { s &+= 0x9E3779B97F4A7C15; var z = s; z = (z ^ (z >> 30)) &* 0xBF58476D1CE4E5B9
        z = (z ^ (z >> 27)) &* 0x94D049BB133111EB; return z ^ (z >> 31) }
}
// Smooth value noise: stains, damp and uneven paint.
func hash(_ x: Int, _ y: Int, _ seed: Int) -> Double {
    var g = RNG(s: UInt64(bitPattern: Int64(x &* 73856093 ^ y &* 19349663 ^ seed &* 83492791)))
    return Double(g.next() % 10000) / 10000
}
func noise(_ x: Double, _ y: Double, _ cell: Double, _ seed: Int) -> Double {
    let fx = x / cell, fy = y / cell, ix = Int(fx), iy = Int(fy)
    var tx = fx - Double(ix), ty = fy - Double(iy)
    tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty)
    let a = hash(ix, iy, seed), b = hash(ix + 1, iy, seed), c = hash(ix, iy + 1, seed), d = hash(ix + 1, iy + 1, seed)
    return (a + (b - a) * tx) * (1 - ty) + (c + (d - c) * tx) * ty
}
typealias RGB = (Double, Double, Double)
func save(_ name: String, _ pixel: (Int, Int) -> RGB) {
    let ctx = CGContext(data: nil, width: S, height: S, bitsPerComponent: 8, bytesPerRow: S * 4,
                        space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    let p = ctx.data!.bindMemory(to: UInt8.self, capacity: S * S * 4)
    for y in 0..<S { for x in 0..<S {
        let c = pixel(x, y), i = (y * S + x) * 4
        p[i] = UInt8(max(0, min(255, c.0))); p[i + 1] = UInt8(max(0, min(255, c.1))); p[i + 2] = UInt8(max(0, min(255, c.2))); p[i + 3] = 255
    } }
    let rep = NSBitmapImageRep(cgImage: ctx.makeImage()!)
    try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: "\(out)/\(name).png"))
}
func scale(_ c: RGB, _ k: Double) -> RGB { (c.0 * k, c.1 * k, c.2 * k) }

// Brickwork: returns the shade of the brick at (x, y) and whether it is mortar.
func brick(_ x: Int, _ y: Int) -> (tone: Double, mortar: Bool, edge: Double) {
    let course = 27, length = 66, row = y / course
    let shifted = x + (row % 2) * (length / 2), column = shifted / length
    let dy = y % course, dx = shifted % length
    let mortar = dy < 4 || dx < 4
    let edge = dy < 7 ? 1.18 : (dy > course - 5 ? 0.82 : 1.0)
    return (0.78 + hash(column, row, 5) * 0.4, mortar, edge)
}
func grain(_ x: Int, _ y: Int) -> Double { 0.93 + hash(x, y, 11) * 0.14 }

// Old brick under a patchy coat of lime: where the coat has worn off, the brick shows.
func wallPixel(_ x: Int, _ y: Int) -> RGB {
    let b = brick(x, y), g = grain(x, y), fx = Double(x), fy = Double(y)
    let paint = noise(fx, fy, 120, 51) * 0.55 + noise(fx, fy, 28, 52) * 0.3 + noise(fx, fy, 6, 53) * 0.15
    if paint < 0.63 { return scale((214, 206, 188), (b.mortar ? 0.82 : 0.96 + (b.edge - 1) * 0.6) * g) }
    if b.mortar { return scale((150, 134, 116), g) }
    let k = (1 + (b.tone - 0.98) * 0.8) * b.edge * g * (0.88 + noise(fx, fy, 34, 2) * 0.24)
    return scale((146, 70, 48), k)
}

// The two sides start at different columns of the same wall, so they do not look like copies.
for (side, shift) in [("left", 0), ("right", 431)] {
    save("street-mural-side-lime-\(side)-v1") { x, y in wallPixel(x + shift, y) }
}
