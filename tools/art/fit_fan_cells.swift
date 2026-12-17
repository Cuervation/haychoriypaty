// Moves every supporter drawing of a fan atlas fully inside its own grid cell, so the game (which crops each
// variant/pose with a uniform columns x rows grid, FanAtlasLayout.SourceRect) never cuts a head or a pair of
// shoes and never shows the neighbour's hair or shoes at a cell edge (visual audit 2026-12-09, All Boys).
// Nothing is redrawn or rescaled: each drawing is moved vertically, as is, by whole pixels.
//
// Each drawing is found by its outline: 8-connected opaque pixels (plus their faint antialiasing halo) belong to the
// cell holding the centre of their bounding box, so shoes that dip into the next cell travel with their owner.
// Drawings that touch each other, and transparent pixels, are split at the emptiest row near the cell boundary.
// Only a drawing that leaves its cell is moved, by the smallest shift that puts it inside with a 1 px transparent
// margin (bilinear sampling); one taller than its cell keeps its head whole and loses the bottom of the shoes.
// Atlases passed together form one animation family (e.g. stride + passing poses): each cell gets the same shift
// in all of them so the poses do not jump.
//
// Usage: swift tools/art/fit_fan_cells.swift <columns> <rows> [--apply] <atlas.png> [<pose2.png> ...]
// Without --apply it only reports. Pixels are copied byte for byte (no colour conversion, no premultiplication).
import Foundation
import CoreGraphics
import ImageIO
import UniformTypeIdentifiers

var args = Array(CommandLine.arguments.dropFirst())
guard args.count >= 3, let columns = Int(args[0]), let rows = Int(args[1]) else {
    fatalError("usage: fit_fan_cells.swift <columns> <rows> [--apply] <atlas.png> [...]")
}
args.removeFirst(2)
let apply = args.first == "--apply"
if apply { args.removeFirst() }
let margin = 1
let alphaThreshold: UInt8 = 24

struct Atlas {
    let path: String
    let image: CGImage
    var bytes: [UInt8]
    let width: Int, height: Int, bytesPerRow: Int, alphaOffset: Int
    func alpha(_ x: Int, _ y: Int) -> UInt8 { bytes[y * bytesPerRow + x * 4 + alphaOffset] }
}

func load(_ path: String) -> Atlas {
    guard let src = CGImageSourceCreateWithURL(URL(fileURLWithPath: path) as CFURL, nil),
          let image = CGImageSourceCreateImageAtIndex(src, 0, nil) else { fatalError("cannot read \(path)") }
    guard image.bitsPerComponent == 8, image.bitsPerPixel == 32,
          let data = image.dataProvider?.data as Data? else { fatalError("\(path): expected 8-bit RGBA") }
    let info = image.alphaInfo
    let alphaOffset: Int
    switch info {
    case .last, .premultipliedLast: alphaOffset = 3
    case .first, .premultipliedFirst: alphaOffset = 0
    default: fatalError("\(path): unsupported alpha layout \(info.rawValue)")
    }
    return Atlas(path: path, image: image, bytes: [UInt8](data), width: image.width, height: image.height,
                 bytesPerRow: image.bytesPerRow, alphaOffset: alphaOffset)
}

func save(_ atlas: Atlas) {
    let provider = CGDataProvider(data: Data(atlas.bytes) as CFData)!
    let out = CGImage(width: atlas.width, height: atlas.height, bitsPerComponent: 8, bitsPerPixel: 32,
                      bytesPerRow: atlas.bytesPerRow, space: atlas.image.colorSpace ?? CGColorSpaceCreateDeviceRGB(),
                      bitmapInfo: atlas.image.bitmapInfo, provider: provider, decode: nil, shouldInterpolate: false,
                      intent: .defaultIntent)!
    let url = URL(fileURLWithPath: atlas.path)
    let dest = CGImageDestinationCreateWithURL(url as CFURL, UTType.png.identifier as CFString, 1, nil)!
    CGImageDestinationAddImage(dest, out, nil)
    guard CGImageDestinationFinalize(dest) else { fatalError("cannot write \(atlas.path)") }
}

var atlases = args.map(load)
let width = atlases[0].width, height = atlases[0].height
for a in atlases where a.width != width || a.height != height { fatalError("\(a.path): size differs from the family") }

func cellX(_ c: Int) -> (Int, Int) { (c * width / columns, (c + 1) * width / columns) }
func cellY(_ r: Int) -> (Int, Int) { (r * height / rows, (r + 1) * height / rows) }

func opaqueCount(_ a: Atlas, _ y: Int, _ x0: Int, _ x1: Int) -> Int {
    var n = 0
    for x in x0..<x1 where a.alpha(x, y) > alphaThreshold { n += 1 }
    return n
}

// Separators (one list per atlas and column): emptiest row within 20% of a cell around each inner boundary.
func separators(_ a: Atlas, _ c: Int) -> [Int] {
    let (x0, x1) = cellX(c)
    var result = [0]
    let window = height / rows / 5
    for r in 1..<rows {
        let boundary = cellY(r).0
        var best = boundary, bestCount = Int.max
        for y in (boundary - window)...(boundary + window) {
            let n = opaqueCount(a, y, x0, x1)
            if n < bestCount || (n == bestCount && abs(y - boundary) < abs(best - boundary)) { best = y; bestCount = n }
        }
        result.append(best)
    }
    result.append(height)
    return result
}

// Owner cell row of every pixel: by outline component when it is clear, by separator otherwise.
func owners(_ a: Atlas, _ seps: [[Int]]) -> [Int8] {
    var owner = [Int8](repeating: -1, count: width * height)
    func sepRow(_ x: Int, _ y: Int) -> Int {
        let c = min(columns - 1, x * columns / width)
        var r = 0
        while r < rows - 1 && y >= seps[c][r + 1] { r += 1 }
        return r
    }
    var label = [Int32](repeating: -1, count: width * height)
    var next: Int32 = 0
    var compOwner: [Int8] = []
    for start in 0..<(width * height) where label[start] < 0 && a.alpha(start % width, start / width) > alphaThreshold {
        var stack = [start], pixels: [Int] = []
        label[start] = next
        var minX = width, maxX = 0, minY = height, maxY = 0
        while let p = stack.popLast() {
            pixels.append(p)
            let x = p % width, y = p / width
            minX = min(minX, x); maxX = max(maxX, x); minY = min(minY, y); maxY = max(maxY, y)
            for dy in -1...1 { for dx in -1...1 {
                let nx = x + dx, ny = y + dy
                if nx < 0 || ny < 0 || nx >= width || ny >= height { continue }
                let q = ny * width + nx
                if label[q] < 0 && a.alpha(nx, ny) > alphaThreshold { label[q] = next; stack.append(q) }
            } }
        }
        let cx = (minX + maxX) / 2, cy = (minY + maxY) / 2
        let c0 = minX * columns / width, c1 = maxX * columns / width
        let cellH = height / rows
        // A component wider than one column or taller than one cell joins several drawings: split it by separators.
        let merged = c0 != c1 || maxY - minY + 1 > cellH
        compOwner.append(merged ? -1 : Int8(sepRowForCentre(cx, cy)))
        for p in pixels { owner[p] = merged ? Int8(sepRow(p % width, p / width)) : compOwner[Int(next)] }
        next += 1
    }
    func sepRowForCentre(_ x: Int, _ y: Int) -> Int { min(rows - 1, y * rows / height) }
    // Faint halo pixels (0 < alpha <= threshold) next to an owned pixel follow it (two steps); the rest by separator.
    for _ in 0..<2 {
        var updates: [(Int, Int8)] = []
        for y in 0..<height { for x in 0..<width where owner[y * width + x] < 0 && a.alpha(x, y) > 0 {
            var found: Int8 = -1
            for dy in -1...1 { for dx in -1...1 where found < 0 {
                let nx = x + dx, ny = y + dy
                if nx < 0 || ny < 0 || nx >= width || ny >= height { continue }
                let o = owner[ny * width + nx]
                if o >= 0 && nx * columns / width == x * columns / width { found = o }
            } }
            if found >= 0 { updates.append((y * width + x, found)) }
        } }
        for (p, o) in updates { owner[p] = o }
    }
    for y in 0..<height { for x in 0..<width where owner[y * width + x] < 0 { owner[y * width + x] = Int8(sepRow(x, y)) } }
    return owner
}

var changed = false
var report: [String] = []
let seps: [[[Int]]] = atlases.map { a in (0..<columns).map { separators(a, $0) } }
let owner = atlases.indices.map { owners(atlases[$0], seps[$0]) }
var shifts = [[Int]](repeating: [Int](repeating: 0, count: rows), count: columns)
for c in 0..<columns {
    let (x0, x1) = cellX(c)
    for r in 0..<rows {
        let (y0, y1) = cellY(r)
        var low = Int.min, high = Int.max, outside = false
        for (i, a) in atlases.enumerated() {
            var top = -1, bottom = -1
            for y in 0..<height { for x in x0..<x1 where owner[i][y * width + x] == Int8(r) && a.alpha(x, y) > alphaThreshold {
                if top < 0 { top = y }; bottom = y; break
            } }
            guard top >= 0 else { continue }
            if top < y0 || bottom > y1 - 1 { outside = true }
            low = max(low, y0 + margin - top)
            high = min(high, y1 - 1 - margin - bottom)
        }
        guard outside, low != Int.min else { continue }
        let shift = low <= high ? (low > 0 ? low : (high < 0 ? high : 0)) : low
        if shift != 0 {
            shifts[c][r] = shift; changed = true
            report.append("c\(c)r\(r) \(shift > 0 ? "baja" : "sube") \(abs(shift)) px" + (low > high ? " (no entra: pierde \(low - high) px de suela)" : ""))
        }
    }
}

let names = atlases.map { URL(fileURLWithPath: $0.path).lastPathComponent }.joined(separator: ", ")
print("\(names) [\(columns)x\(rows), celda \(width / columns)x\(height / rows)]: " + (changed ? report.joined(separator: "; ") : "OK"))

if apply && changed {
    for i in atlases.indices {
        var out = [UInt8](repeating: 0, count: atlases[i].bytes.count)
        // Keep any padding bytes beyond the pixels of each row.
        for y in 0..<height {
            let rowStart = y * atlases[i].bytesPerRow
            for b in (width * 4)..<atlases[i].bytesPerRow { out[rowStart + b] = atlases[i].bytes[rowStart + b] }
        }
        let bpr = atlases[i].bytesPerRow
        for y in 0..<height { for x in 0..<width {
            let r = Int(owner[i][y * width + x]), c = min(columns - 1, x * columns / width)
            let ty = y + shifts[c][r], (y0, y1) = cellY(r)
            guard ty >= y0 && ty < y1 else { continue }
            let s = y * bpr + x * 4, d = ty * bpr + x * 4
            if atlases[i].alpha(x, y) == 0 && out[d + atlases[i].alphaOffset] != 0 { continue } // never erase a drawing
            for b in 0..<4 { out[d + b] = atlases[i].bytes[s + b] }
        } }
        atlases[i].bytes = out
        save(atlases[i])
    }
}
