// Visual QA helper (macOS, no dependencies): contact sheets and capture-to-capture regression diffs.
//
// Contact sheet: tiles every image whose name matches a substring, with its name as caption.
//   swift tools/qa/contact_sheet.swift sheet <dir> <out.jpg> [filter] [columns=6] [tileWidth=240]
// Regression diff: compares images with the same file name in two runs (for example two days of
// Logs/VisualQA/<date>/<suite>), prints the mean absolute difference per image and writes a heat map
// of changed pixels for those above the threshold.
//   swift tools/qa/contact_sheet.swift diff <baselineDir> <currentDir> <outDir> [threshold=2.0]
// Marked capture: copies an image with red frames (pixel coordinates, origin top-left) and a short label each,
// for defect evidence.
//   swift tools/qa/contact_sheet.swift mark <in.jpg> <out.jpg> "x,y,w,h,label" ["x,y,w,h,label" ...]
import AppKit
import Foundation

func loadCG(_ path: String) -> CGImage? {
    guard let image = NSImage(contentsOfFile: path) else { return nil }
    var rect = CGRect(origin: .zero, size: image.size)
    return image.cgImage(forProposedRect: &rect, context: nil, hints: nil)
}

func writeJPG(_ image: CGImage, _ path: String, quality: Double = 0.85) {
    let rep = NSBitmapImageRep(cgImage: image)
    let data = rep.representation(using: .jpeg, properties: [.compressionFactor: quality])!
    try! data.write(to: URL(fileURLWithPath: path))
}

func rgba(_ image: CGImage, width: Int, height: Int) -> [UInt8] {
    var buffer = [UInt8](repeating: 0, count: width * height * 4)
    let ctx = CGContext(data: &buffer, width: width, height: height, bitsPerComponent: 8, bytesPerRow: width * 4,
                        space: CGColorSpaceCreateDeviceRGB(), bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    ctx.draw(image, in: CGRect(x: 0, y: 0, width: width, height: height))
    return buffer
}

func sheet(_ args: [String]) {
    let dir = args[0], out = args[1]
    let filter = args.count > 2 ? args[2] : ""
    let columns = args.count > 3 ? Int(args[3])! : 6
    let tileW = args.count > 4 ? Int(args[4])! : 240
    let files = (try! FileManager.default.contentsOfDirectory(atPath: dir))
        .filter { ($0.hasSuffix(".jpg") || $0.hasSuffix(".png")) && (filter.isEmpty || $0.contains(filter)) }
        .sorted()
    guard !files.isEmpty else { print("no images"); return }
    let images = files.compactMap { f -> (String, CGImage)? in loadCG(dir + "/" + f).map { (f, $0) } }
    let maxAspect = images.map { Double($0.1.height) / Double($0.1.width) }.max() ?? 2
    let tileH = Int(Double(tileW) * maxAspect)
    let caption = 28
    let rows = (images.count + columns - 1) / columns
    let W = columns * tileW, H = rows * (tileH + caption)
    let ctx = CGContext(data: nil, width: W, height: H, bitsPerComponent: 8, bytesPerRow: 0,
                        space: CGColorSpaceCreateDeviceRGB(), bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    ctx.setFillColor(CGColor(red: 0.12, green: 0.12, blue: 0.12, alpha: 1))
    ctx.fill(CGRect(x: 0, y: 0, width: W, height: H))
    let ns = NSGraphicsContext(cgContext: ctx, flipped: false)
    NSGraphicsContext.current = ns
    for (i, (name, img)) in images.enumerated() {
        let col = i % columns, row = i / columns
        let x = col * tileW
        let yTop = H - row * (tileH + caption)
        let h = Int(Double(tileW) * Double(img.height) / Double(img.width))
        ctx.draw(img, in: CGRect(x: x, y: yTop - caption - h, width: tileW, height: h))
        let label = (name as NSString).deletingPathExtension
        let attrs: [NSAttributedString.Key: Any] = [.font: NSFont.systemFont(ofSize: 9), .foregroundColor: NSColor.white]
        NSAttributedString(string: label, attributes: attrs)
            .draw(in: CGRect(x: x + 2, y: yTop - caption + 1, width: tileW - 4, height: caption - 2))
    }
    NSGraphicsContext.current = nil
    writeJPG(ctx.makeImage()!, out)
    print("sheet \(out): \(images.count) images, \(W)x\(H)")
}

func diff(_ args: [String]) {
    let base = args[0], cur = args[1], out = args[2]
    let threshold = args.count > 3 ? Double(args[3])! : 2.0
    try? FileManager.default.createDirectory(atPath: out, withIntermediateDirectories: true)
    let files = (try! FileManager.default.contentsOfDirectory(atPath: cur)).filter { $0.hasSuffix(".jpg") || $0.hasSuffix(".png") }.sorted()
    var changed = 0, compared = 0, missing = 0
    for f in files {
        guard let b = loadCG(base + "/" + f) else { missing += 1; print("NEW  \(f)"); continue }
        guard let c = loadCG(cur + "/" + f) else { continue }
        let w = min(b.width, c.width) / 2, h = min(b.height, c.height) / 2
        let pb = rgba(b, width: w, height: h), pc = rgba(c, width: w, height: h)
        var sum = 0.0
        var heat = [UInt8](repeating: 0, count: w * h * 4)
        for i in stride(from: 0, to: w * h * 4, by: 4) {
            let d = (abs(Int(pb[i]) - Int(pc[i])) + abs(Int(pb[i + 1]) - Int(pc[i + 1])) + abs(Int(pb[i + 2]) - Int(pc[i + 2]))) / 3
            sum += Double(d)
            let r: Double = Double(pc[i]) * 0.3
            let gg: Double = Double(pc[i + 1]) * 0.59
            let bb: Double = Double(pc[i + 2]) * 0.11
            let g = UInt8((r + gg + bb) / 3.0)
            heat[i] = d > 24 ? 255 : g; heat[i + 1] = d > 24 ? 0 : g; heat[i + 2] = d > 24 ? 0 : g; heat[i + 3] = 255
        }
        compared += 1
        let mean = sum / Double(w * h)
        let tag = mean > threshold ? "DIFF" : "same"
        if mean > threshold {
            changed += 1
            let ctx = CGContext(data: &heat, width: w, height: h, bitsPerComponent: 8, bytesPerRow: w * 4,
                                space: CGColorSpaceCreateDeviceRGB(), bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
            writeJPG(ctx.makeImage()!, out + "/" + (f as NSString).deletingPathExtension + "-diff.jpg")
        }
        print(String(format: "%@ %6.2f %@", tag, mean, f))
    }
    print("compared=\(compared) changed=\(changed) newInCurrent=\(missing) threshold=\(threshold)")
}

func mark(_ args: [String]) {
    guard args.count >= 3, let image = loadCG(args[0]) else { print("usage: mark <in> <out> x,y,w,h,label ..."); exit(1) }
    let width = image.width, height = image.height
    let ctx = CGContext(data: nil, width: width, height: height, bitsPerComponent: 8, bytesPerRow: 0,
                        space: CGColorSpaceCreateDeviceRGB(), bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    ctx.draw(image, in: CGRect(x: 0, y: 0, width: width, height: height))
    let stroke = max(3.0, Double(width) / 180.0)
    let fontSize = max(14.0, Double(width) / 30.0)
    NSGraphicsContext.current = NSGraphicsContext(cgContext: ctx, flipped: false)
    for spec in args.dropFirst(2) {
        let parts = spec.split(separator: ",", maxSplits: 4).map(String.init)
        guard parts.count >= 4, let x = Double(parts[0]), let y = Double(parts[1]), let w = Double(parts[2]), let h = Double(parts[3])
        else { print("bad box: \(spec)"); continue }
        let rect = CGRect(x: x, y: Double(height) - y - h, width: w, height: h)
        ctx.setStrokeColor(red: 1, green: 0.05, blue: 0.1, alpha: 1)
        ctx.setLineWidth(stroke)
        ctx.stroke(rect)
        if parts.count == 5 {
            let attrs: [NSAttributedString.Key: Any] = [.font: NSFont.boldSystemFont(ofSize: fontSize), .foregroundColor: NSColor.white]
            let text = NSAttributedString(string: " \(parts[4]) ", attributes: attrs)
            let size = text.size()
            var labelY = rect.maxY + 2
            if labelY + size.height > Double(height) { labelY = rect.minY - size.height - 2 }
            let labelX = min(max(0, rect.minX), Double(width) - size.width)
            let back = CGRect(x: labelX, y: labelY, width: size.width, height: size.height)
            ctx.setFillColor(red: 0.85, green: 0, blue: 0.05, alpha: 0.9)
            ctx.fill(back)
            text.draw(at: CGPoint(x: back.minX, y: back.minY))
        }
    }
    NSGraphicsContext.current = nil
    writeJPG(ctx.makeImage()!, args[1])
    print("marked \(args[1])")
}

let argv = Array(CommandLine.arguments.dropFirst())
guard let mode = argv.first else { print("usage: sheet|diff|mark ..."); exit(1) }
if mode == "sheet" { sheet(Array(argv.dropFirst())) } else if mode == "diff" { diff(Array(argv.dropFirst())) }
else if mode == "mark" { mark(Array(argv.dropFirst())) } else { print("unknown mode"); exit(1) }
