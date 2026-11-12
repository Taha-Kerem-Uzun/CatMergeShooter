using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

// Renders the tangible "Tatlı koleksiyon" cosmetics with per-pixel lighting and material textures.
// PowerShell: Add-Type -Path Tools/CosmeticArt.cs -ReferencedAssemblies System.Drawing; [CosmeticArt]::Run("Assets/Resources/Cosmetics")
public static class CosmeticArt {
 // ---------- pixel buffer ----------
 sealed class Px {
  public readonly int W, H; public readonly float[] R, G, B, A;
  public Px(int w, int h) { W = w; H = h; R = new float[w * h]; G = new float[w * h]; B = new float[w * h]; A = new float[w * h]; }
  public void Over(int i, float r, float g, float b, float a) { if (a <= 0) return; if (a > 1) a = 1; float na = a + A[i] * (1 - a); if (na <= 0) return; R[i] = (r * a + R[i] * A[i] * (1 - a)) / na; G[i] = (g * a + G[i] * A[i] * (1 - a)) / na; B[i] = (b * a + B[i] * A[i] * (1 - a)) / na; A[i] = na; }
  public Bitmap ToBitmap() {
   var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb); var data = bmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb); var bytes = new byte[W * H * 4];
   for (int i = 0; i < W * H; i++) { bytes[i * 4] = B8(B[i]); bytes[i * 4 + 1] = B8(G[i]); bytes[i * 4 + 2] = B8(R[i]); bytes[i * 4 + 3] = B8(A[i]); }
   Marshal.Copy(bytes, 0, data.Scan0, bytes.Length); bmp.UnlockBits(data); return bmp;
  }
  // Composite a GDI+ layer on top (used for crisp details such as sprinkles, buttons and stitches).
  public void Layer(Action<Graphics> draw) {
   using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb)) {
    using (var g = Graphics.FromImage(bmp)) { g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.Clear(Color.Transparent); draw(g); }
    var data = bmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); var bytes = new byte[W * H * 4]; Marshal.Copy(data.Scan0, bytes, 0, bytes.Length); bmp.UnlockBits(data);
    for (int i = 0; i < W * H; i++) { float a = bytes[i * 4 + 3] / 255f; if (a > 0) Over(i, bytes[i * 4 + 2] / 255f, bytes[i * 4 + 1] / 255f, bytes[i * 4] / 255f, a); }
   }
  }
  public void Save(string path) { using (var b = ToBitmap()) b.Save(path, ImageFormat.Png); }
 }
 static byte B8(float v) { v = v < 0 ? 0 : v > 1 ? 1 : v; return (byte)(v * 255 + .5f); }
 static float Clamp(float v) { return v < 0 ? 0 : v > 1 ? 1 : v; }
 static float Smooth(float a, float b, float x) { float t = Clamp((x - a) / (b - a)); return t * t * (3 - 2 * t); }
 static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

 // ---------- noise ----------
 static float Hash(int x, int y, int s) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + s * 982451653); h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; return (h & 0xFFFFFF) / (float)0xFFFFFF; } }
 static float Noise(float x, float y, int s) { int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y); float xf = x - xi, yf = y - yi; float u = xf * xf * (3 - 2 * xf), v = yf * yf * (3 - 2 * yf); return Lerp(Lerp(Hash(xi, yi, s), Hash(xi + 1, yi, s), u), Lerp(Hash(xi, yi + 1, s), Hash(xi + 1, yi + 1, s), u), v); }
 static float Fbm(float x, float y, int s) { float sum = 0, amp = .5f; for (int o = 0; o < 4; o++) { sum += Noise(x, y, s + o * 17) * amp; x *= 2.03f; y *= 2.03f; amp *= .5f; } return sum; }

 // ---------- lighting ----------
 static readonly float LX = -.45f, LY = -.6f, LZ = .66f; // light from upper-left, towards the viewer
 static void Shade(float nx, float ny, float nz, float rough, out float diffuse, out float spec) {
  float l = (float)Math.Sqrt(LX * LX + LY * LY + LZ * LZ); float lx = LX / l, ly = LY / l, lz = LZ / l;
  diffuse = Math.Max(0, nx * lx + ny * ly + nz * lz);
  float hx = lx, hy = ly, hz = lz + 1; float hl = (float)Math.Sqrt(hx * hx + hy * hy + hz * hz); hx /= hl; hy /= hl; hz /= hl;
  spec = (float)Math.Pow(Math.Max(0, nx * hx + ny * hy + nz * hz), rough);
 }

 // ---------- items ----------
 public static void Run(string dir) {
  Directory.CreateDirectory(dir);
  Donut(Path.Combine(dir, "bubble_donut.png"));
  Knit(Path.Combine(dir, "bubble_knit.png"));
  Ceramic(Path.Combine(dir, "figure_ceramic.png"));
  Plush(Path.Combine(dir, "figure_plush.png"));
  Picnic(Path.Combine(dir, "background_picnic.png"));
  Wood(Path.Combine(dir, "background_wood.png"));
 }

 // Glazed strawberry donut ring: torus shading for the dough, a dripping glossy icing and rolled sprinkles.
 static void Donut(string path) {
  int S = 1024; var px = new Px(S, S); float cx = S / 2f, cy = S / 2f, R = S * .39f, a = S * .09f; var rnd = new Random(7);
  for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) {
   float dx = x + .5f - cx, dy = y + .5f - cy, d = (float)Math.Sqrt(dx * dx + dy * dy); float t = (d - R) / a; int i = y * S + x;
   float shadow = Smooth(1.25f, .9f, Math.Abs((float)Math.Sqrt((dx - 10) * (dx - 10) + (dy - 22) * (dy - 22)) - R) / a); px.Over(i, .35f, .2f, .18f, .22f * shadow);
   if (Math.Abs(t) > 1.02f) continue; float edge = Smooth(1.02f, .97f, Math.Abs(t)); float z = (float)Math.Sqrt(Math.Max(0, 1 - t * t)); float ux = dx / Math.Max(d, 1), uy = dy / Math.Max(d, 1);
   float nx = ux * t, ny = uy * t, nz = z; float n = Fbm(x * .05f, y * .05f, 3);
   nx += (n - .5f) * .25f; ny += (Fbm(x * .05f, y * .05f, 9) - .5f) * .25f; float nl = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz); nx /= nl; ny /= nl; nz /= nl;
   float dif, spec; Shade(nx, ny, nz, 12, out dif, out spec);
   float bake = Lerp(.82f, 1f, Smooth(-.2f, .9f, z)) * (.9f + .2f * n); // golden sides, paler centre ring
   float r = .86f * bake, g = .58f * bake, b = .32f * bake; float lit = .35f + .75f * dif;
   float pore = Hash(x / 3, y / 3, 5) > .985f ? .75f : 1f;
   px.Over(i, r * lit * pore + spec * .08f, g * lit * pore + spec * .06f, b * lit * pore + spec * .05f, edge);
   // icing: covers the top band with wavy, dripping outer and inner borders
   double ang = Math.Atan2(dy, dx); float wav = (float)(Math.Sin(ang * 7) * .12 + Math.Sin(ang * 13 + 1.3) * .07 + Math.Sin(ang * 23 + .4) * .04);
   float drip = (float)Math.Pow(Math.Max(0, Math.Sin(ang * 9 + 2.1)), 14) * .28f;
   float outer = .74f + wav + drip, inner = -.70f - wav * .8f;
   if (t < outer && t > inner) {
    float ie = Smooth(outer, outer - .05f, t) * Smooth(inner, inner + .05f, t); float iz = Math.Min(1, z + .18f); float inx = nx * .8f, iny = ny * .8f; float il = (float)Math.Sqrt(inx * inx + iny * iny + iz * iz);
    float idif, ispec; Shade(inx / il, iny / il, iz / il, 60, out idif, out ispec); float rim = Smooth(.06f, 0, Math.Min(outer - t, t - inner)) * .25f;
    float ir = .98f, ig = .62f, ib = .72f; float ilit = .55f + .5f * idif - rim;
    px.Over(i, Math.Min(1, ir * ilit + ispec * .9f), Math.Min(1, ig * ilit + ispec * .9f), Math.Min(1, ib * ilit + ispec * .9f), ie * edge);
   }
  }
  // sprinkles on the icing
  px.Layer(g => {
   Color[] cols = { Color.FromArgb(255, 255, 255, 255), Color.FromArgb(255, 255, 214, 120), Color.FromArgb(255, 150, 210, 240), Color.FromArgb(255, 186, 150, 236), Color.FromArgb(255, 120, 200, 150), Color.FromArgb(255, 245, 120, 140) };
   for (int k = 0; k < 150; k++) {
    double ang = rnd.NextDouble() * Math.PI * 2; float t = (float)(rnd.NextDouble() * 1.2 - .58); float rr = R + t * a; float sx = cx + (float)Math.Cos(ang) * rr, sy = cy + (float)Math.Sin(ang) * rr;
    var st = g.Save(); g.TranslateTransform(sx, sy); g.RotateTransform((float)(rnd.NextDouble() * 180)); var c = cols[rnd.Next(cols.Length)]; float L = 20 + (float)rnd.NextDouble() * 8, Wd = 7;
    using (var p = new GraphicsPath()) { p.AddArc(-L / 2, -Wd / 2, Wd, Wd, 90, 180); p.AddArc(L / 2 - Wd, -Wd / 2, Wd, Wd, 270, 180); p.CloseFigure();
     using (var sh = new SolidBrush(Color.FromArgb(70, 90, 40, 50))) { g.TranslateTransform(2, 3); g.FillPath(sh, p); g.TranslateTransform(-2, -3); }
     using (var br = new LinearGradientBrush(new RectangleF(-L / 2, -Wd / 2, L, Wd), Color.FromArgb(255, Math.Min(255, c.R + 40), Math.Min(255, c.G + 40), Math.Min(255, c.B + 40)), Color.FromArgb(255, c.R * 4 / 5, c.G * 4 / 5, c.B * 4 / 5), 90f)) g.FillPath(br, p); }
    g.Restore(st);
   }
  });
  px.Save(path);
 }

 // One knitted "V" stitch: two slanted plump lobes with soft yarn shading. angle = direction the column runs (degrees).
 static void Stitch(Graphics g, float cx, float cy, float w, float h, float angle, Color c, float light) {
  Func<float, int> L = v => (int)Math.Max(0, Math.Min(255, v));
  var st = g.Save(); g.TranslateTransform(cx, cy); g.RotateTransform(angle);
  for (int side = -1; side <= 1; side += 2) {
   var s2 = g.Save(); g.TranslateTransform(0, side * w * .23f); g.RotateTransform(side * 28);
   float lw = h * 1.12f, lh = w * .5f;
   using (var p = new GraphicsPath()) {
    p.AddEllipse(-lw / 2, -lh / 2, lw, lh);
    var hi = Color.FromArgb(255, L(c.R * light * 1.12f + 14), L(c.G * light * 1.12f + 14), L(c.B * light * 1.12f + 14)); var lo = Color.FromArgb(255, L(c.R * light * .6f), L(c.G * light * .6f), L(c.B * light * .6f));
    using (var b = new PathGradientBrush(p) { CenterPoint = new PointF(-lw * .1f, -lh * .15f), CenterColor = hi, SurroundColors = new[] { lo } }) g.FillPath(b, p);
   }
   g.Restore(s2);
  }
  g.Restore(st);
 }

 // Hand-knitted wool wreath: shaded tube covered with explicit stockinette stitches, a cream accent row and a wooden button.
 static void Knit(string path) {
  int S = 1024; var px = new Px(S, S); float cx = S / 2f, cy = S / 2f, R = S * .39f, a = S * .085f;
  Color yarn = Color.FromArgb(255, 196, 176, 238), cream = Color.FromArgb(255, 252, 244, 236);
  for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) {
   float dx = x + .5f - cx, dy = y + .5f - cy, d = (float)Math.Sqrt(dx * dx + dy * dy); int i = y * S + x; float t = (d - R) / a;
   float shadow = Smooth(1.3f, .9f, Math.Abs((float)Math.Sqrt((dx - 8) * (dx - 8) + (dy - 22) * (dy - 22)) - R) / a); px.Over(i, .3f, .2f, .3f, .22f * shadow);
   if (Math.Abs(t) > 1.0f) continue; float z = (float)Math.Sqrt(Math.Max(0, 1 - t * t)); float ux = dx / Math.Max(d, 1), uy = dy / Math.Max(d, 1);
   float dif, spec; Shade(ux * t, uy * t, z, 6, out dif, out spec); float lit = .42f + .42f * dif;
   px.Over(i, yarn.R / 255f * lit, yarn.G / 255f * lit, yarn.B / 255f * lit, Smooth(1f, .96f, Math.Abs(t)));
  }
  px.Layer(g => {
   int cols = 46, rows = 7;
   for (int r = 0; r < rows; r++) {
    float phi = (float)(-Math.PI / 2 * .92 + Math.PI * .92 * (r + .5) / rows); float t = (float)Math.Sin(phi); float dphi = (float)(Math.PI * .92 / rows);
    float rr = R + t * a; float across = a * (float)Math.Cos(phi) * dphi * 1.1f; float along = (float)(2 * Math.PI * rr / cols) * 1.05f;
    for (int c = 0; c < cols; c++) {
     double ang = (c + (r % 2) * .5) * 2 * Math.PI / cols; float ux = (float)Math.Cos(ang), uy = (float)Math.Sin(ang);
     float dif, spec; Shade(ux * t, uy * t, (float)Math.Cos(phi), 6, out dif, out spec); float light = .8f + .4f * dif;
     // the stitch column runs across the tube (radially); its V width lies along the ring
     Stitch(g, cx + ux * rr, cy + uy * rr, along, across, (float)(ang * 180 / Math.PI), r == 3 ? cream : yarn, light);
    }
   }
   var rnd = new Random(4);
   for (int k = 0; k < 260; k++) { double ang = rnd.NextDouble() * Math.PI * 2; float rr = R + (rnd.NextDouble() < .5 ? -1 : 1) * a * (.96f + (float)rnd.NextDouble() * .1f); float x0 = cx + (float)Math.Cos(ang) * rr, y0 = cy + (float)Math.Sin(ang) * rr; float da = (float)(rnd.NextDouble() - .5) * 2.4f; float o = rr > R ? 1 : -1;
    using (var pen = new Pen(Color.FromArgb(110, 214, 200, 244), 1.3f)) g.DrawBezier(pen, x0, y0, x0 + (float)Math.Cos(ang + da) * 6 * o, y0 + (float)Math.Sin(ang + da) * 6 * o, x0 + (float)Math.Cos(ang - da) * 10 * o, y0 + (float)Math.Sin(ang - da) * 10 * o, x0 + (float)Math.Cos(ang) * 14 * o, y0 + (float)Math.Sin(ang) * 14 * o); }
   float bx = cx + R * .71f, by = cy - R * .71f, br = 62;
   using (var sh = new SolidBrush(Color.FromArgb(80, 60, 30, 40))) g.FillEllipse(sh, bx - br + 6, by - br + 10, br * 2, br * 2);
   using (var p = new GraphicsPath()) { p.AddEllipse(bx - br, by - br, br * 2, br * 2); using (var b = new PathGradientBrush(p) { CenterPoint = new PointF(bx - 18, by - 22), CenterColor = Color.FromArgb(255, 226, 176, 118), SurroundColors = new[] { Color.FromArgb(255, 150, 96, 54) } }) g.FillPath(b, p); }
   for (int k = 0; k < 9; k++) using (var pen = new Pen(Color.FromArgb(50, 110, 64, 30), 2)) g.DrawArc(pen, bx - br + 10 + k * 3, by - br + 14 + k * 2, br * 2 - 20 - k * 6, br * 2 - 30 - k * 4, 200 + k * 7, 120);
   using (var pen = new Pen(Color.FromArgb(120, 110, 66, 34), 5)) g.DrawEllipse(pen, bx - br * .62f, by - br * .62f, br * 1.24f, br * 1.24f);
   for (int k = 0; k < 4; k++) { float hx = bx + (k % 2 == 0 ? -14 : 14), hy = by + (k < 2 ? -14 : 14); using (var h = new SolidBrush(Color.FromArgb(255, 92, 54, 30))) g.FillEllipse(h, hx - 8, hy - 8, 16, 16); }
   using (var pen = new Pen(Color.FromArgb(255, 245, 238, 250), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawLine(pen, bx - 14, by - 14, bx + 14, by + 14); g.DrawLine(pen, bx + 14, by - 14, bx - 14, by + 14); }
   using (var gl = new SolidBrush(Color.FromArgb(90, 255, 255, 255))) g.FillEllipse(gl, bx - 42, by - 46, 34, 20);
  });
  px.Save(path);
 }

 // Glazed porcelain cat figurine: sphere-ish shading per part, cobalt hand-painted flowers, gold collar, glossy highlights.
 static void Ceramic(string path) {
  int W = 768, H = 900; var px = new Px(W, H);
  // parts as ellipses (cx, cy, rx, ry) in drawing order
  float[][] parts = { new float[] { 384, 800, 250, 62 }, new float[] { 384, 610, 210, 215 }, new float[] { 560, 700, 62, 120 }, new float[] { 384, 330, 175, 150 } };
  for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
   int i = y * W + x; float fx = x + .5f, fy = y + .5f;
   float sh = Smooth(1.0f, .6f, (float)Math.Sqrt(Math.Pow((fx - 400) / 290, 2) + Math.Pow((fy - 860) / 40, 2))); px.Over(i, .3f, .25f, .3f, .3f * sh);
   for (int p = 0; p < parts.Length; p++) {
    var q = parts[p]; float ex = (fx - q[0]) / q[2], ey = (fy - q[1]) / q[3]; float r2 = ex * ex + ey * ey;
    // ears are triangles merged into the head part
    if (p == 3) { r2 = Math.Min(r2, Ear(fx, fy, 268, 140, 330, 230, 236, 250)); r2 = Math.Min(r2, Ear(fx, fy, 500, 140, 532, 250, 438, 230)); }
    if (r2 > 1.03f) continue; float edge = Smooth(1.03f, .97f, r2); float nz = (float)Math.Sqrt(Math.Max(0, 1 - Math.Min(1, r2))); float nx = ex * .9f, ny = ey * .9f;
    if (p == 0) { nz = Math.Max(nz, .3f); ny = ey * .3f - .5f; } // the base is a flat-topped plinth
    float nl = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz); float dif, spec; Shade(nx / nl, ny / nl, nz / nl, 90, out dif, out spec);
    float cr = .97f, cg = .96f, cb = .94f; if (p == 0) { cr = .62f; cg = .78f; cb = .92f; }
    float lit = .5f + .55f * dif; float rimc = Smooth(.7f, 1f, r2) * .12f;
    px.Over(i, Math.Min(1, cr * lit - rimc + spec * 1.1f), Math.Min(1, cg * lit - rimc + spec * 1.1f), Math.Min(1, cb * lit - rimc * .5f + spec * 1.1f), edge);
   }
  }
  px.Layer(g => {
   Color cobalt = Color.FromArgb(230, 52, 92, 170), pink = Color.FromArgb(220, 244, 160, 178), ink = Color.FromArgb(255, 60, 60, 90);
   // inner ears
   using (var e1 = new GraphicsPath()) { e1.AddPolygon(new[] { new PointF(282, 168), new PointF(320, 228), new PointF(254, 240) }); using (var b = new SolidBrush(pink)) g.FillPath(b, e1); }
   using (var e2 = new GraphicsPath()) { e2.AddPolygon(new[] { new PointF(486, 168), new PointF(448, 228), new PointF(514, 240) }); using (var b = new SolidBrush(pink)) g.FillPath(b, e2); }
   // painted face
   using (var pen = new Pen(ink, 7) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawArc(pen, 300, 318, 56, 34, 200, 140); g.DrawArc(pen, 412, 318, 56, 34, 200, 140); g.DrawArc(pen, 350, 372, 34, 26, 10, 160); g.DrawArc(pen, 384, 372, 34, 26, 10, 160); }
   using (var nose = new SolidBrush(pink)) g.FillEllipse(nose, 372, 360, 24, 16);
   using (var blush = new SolidBrush(Color.FromArgb(90, 244, 140, 160))) { g.FillEllipse(blush, 268, 370, 60, 30); g.FillEllipse(blush, 440, 370, 60, 30); }
   using (var pen = new Pen(Color.FromArgb(160, 90, 90, 110), 3)) { g.DrawLine(pen, 250, 380, 312, 388); g.DrawLine(pen, 250, 402, 312, 398); g.DrawLine(pen, 518, 380, 456, 388); g.DrawLine(pen, 518, 402, 456, 398); }
   // cobalt hand-painted flowers on the body
   Action<float, float, float> flower = (fx, fy, s) => { using (var b = new SolidBrush(cobalt)) for (int k = 0; k < 5; k++) { double an = k * Math.PI * 2 / 5; g.FillEllipse(b, fx + (float)Math.Cos(an) * s - s * .55f, fy + (float)Math.Sin(an) * s - s * .55f, s * 1.1f, s * 1.1f); } using (var c = new SolidBrush(Color.FromArgb(255, 240, 200, 110))) g.FillEllipse(c, fx - s * .4f, fy - s * .4f, s * .8f, s * .8f); };
   flower(300, 620, 22); flower(452, 690, 26); flower(380, 560, 16); flower(330, 720, 14);
   using (var pen = new Pen(cobalt, 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawBezier(pen, 300, 650, 320, 700, 360, 700, 380, 760); g.DrawBezier(pen, 452, 720, 430, 760, 400, 750, 384, 790); }
   using (var leaf = new SolidBrush(Color.FromArgb(220, 52, 92, 170))) { g.FillEllipse(leaf, 340, 690, 26, 14); g.FillEllipse(leaf, 420, 742, 26, 14); }
   // painted stripes on the tail
   using (var pen = new Pen(cobalt, 9) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawArc(pen, 520, 620, 80, 40, 200, 140); g.DrawArc(pen, 518, 680, 84, 40, 200, 140); g.DrawArc(pen, 522, 740, 80, 40, 200, 140); }
   // gold collar with bell
   using (var p = new GraphicsPath()) { p.AddArc(250, 438, 268, 70, 10, 160); using (var pen = new Pen(Color.FromArgb(255, 216, 168, 72), 18) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawPath(pen, p); using (var pen = new Pen(Color.FromArgb(200, 255, 236, 170), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawPath(pen, p); }
   using (var p = new GraphicsPath()) { p.AddEllipse(364, 488, 40, 40); using (var b = new PathGradientBrush(p) { CenterPoint = new PointF(376, 498), CenterColor = Color.FromArgb(255, 255, 240, 180), SurroundColors = new[] { Color.FromArgb(255, 196, 140, 50) } }) g.FillPath(b, p); }
   // gold rim around the plinth
   using (var pen = new Pen(Color.FromArgb(255, 216, 168, 72), 7)) g.DrawArc(pen, 136, 760, 496, 100, 10, 160);
   // glaze highlights
   using (var hl = new SolidBrush(Color.FromArgb(150, 255, 255, 255))) { g.FillEllipse(hl, 286, 228, 70, 30); g.FillEllipse(hl, 250, 470, 40, 90); g.FillEllipse(hl, 560, 610, 16, 40); }
  });
  px.Save(path);
 }
 static float Ear(float x, float y, float ax, float ay, float bx, float by, float cx, float cy) {
  // returns <1 inside the triangle with a soft border, compatible with the ellipse r2 measure
  float d1 = Side(x, y, ax, ay, bx, by), d2 = Side(x, y, bx, by, cx, cy), d3 = Side(x, y, cx, cy, ax, ay);
  bool inside = (d1 >= 0 && d2 >= 0 && d3 >= 0) || (d1 <= 0 && d2 <= 0 && d3 <= 0); if (!inside) return 9;
  float m = Math.Min(Math.Abs(d1), Math.Min(Math.Abs(d2), Math.Abs(d3))); return Math.Max(0, 1 - m / 30f) * .99f;
 }
 static float Side(float x, float y, float ax, float ay, float bx, float by) { float len = (float)Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)); return ((bx - ax) * (y - ay) - (by - ay) * (x - ax)) / len; }

 // Cotton plush cat: soft shading, woven fabric texture, stitched seams, button eyes and a sewn-in label.
 static void Plush(string path) {
  int W = 768, H = 900; var px = new Px(W, H);
  float[][] parts = { new float[] { 384, 640, 230, 220 }, new float[] { 220, 790, 70, 52 }, new float[] { 548, 790, 70, 52 }, new float[] { 384, 340, 220, 175 } };
  for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
   int i = y * W + x; float fx = x + .5f, fy = y + .5f;
   float sh = Smooth(1.0f, .55f, (float)Math.Sqrt(Math.Pow((fx - 400) / 300, 2) + Math.Pow((fy - 850) / 46, 2))); px.Over(i, .3f, .22f, .26f, .32f * sh);
   for (int p = 0; p < parts.Length; p++) {
    var q = parts[p]; float ex = (fx - q[0]) / q[2], ey = (fy - q[1]) / q[3]; float r2 = ex * ex + ey * ey;
    if (p == 3) { r2 = Math.Min(r2, Ear(fx, fy, 196, 120, 300, 210, 186, 280)); r2 = Math.Min(r2, Ear(fx, fy, 572, 120, 582, 280, 468, 210)); }
    float fuzz = (Fbm(fx * .09f, fy * .09f, 40) - .5f) * .07f; r2 += fuzz;
    if (r2 > 1.02f) continue; float edge = Smooth(1.02f, .95f, r2); float nz = (float)Math.Sqrt(Math.Max(0, 1 - Math.Min(1, r2))); float nl = (float)Math.Sqrt(ex * ex * .5f + ey * ey * .5f + nz * nz);
    float dif, spec; Shade(ex * .7f / nl, ey * .7f / nl, nz / nl, 4, out dif, out spec);
    // woven cotton: fine crossing threads + fibre noise
    float weave = .5f + .25f * (float)Math.Sin(fx * 1.6f) * (float)Math.Sin(fy * 1.6f + ((int)(fx / 4) % 2) * 1.5f); float fib = Fbm(fx * .5f, fy * .5f, 50);
    float cr = .99f, cg = .82f, cb = .70f; if (p == 1 || p == 2) { cr = .99f; cg = .93f; cb = .86f; }
    float lit = (.45f + .6f * dif) * (.9f + .12f * weave + .1f * fib);
    px.Over(i, cr * lit, cg * lit, cb * lit, edge);
   }
  }
  px.Layer(g => {
   Color seam = Color.FromArgb(200, 170, 110, 90), thread = Color.FromArgb(230, 140, 80, 80);
   // tabby stripes printed on the fabric
   using (var b = new SolidBrush(Color.FromArgb(70, 220, 130, 80))) { g.FillEllipse(b, 340, 190, 22, 70); g.FillEllipse(b, 376, 180, 22, 78); g.FillEllipse(b, 412, 190, 22, 70); g.FillEllipse(b, 186, 560, 80, 24); g.FillEllipse(b, 502, 560, 80, 24); g.FillEllipse(b, 180, 620, 70, 22); g.FillEllipse(b, 518, 620, 70, 22); }
   // inner ears (felt)
   using (var b = new SolidBrush(Color.FromArgb(255, 246, 170, 180))) { g.FillPolygon(b, new[] { new PointF(206, 150), new PointF(278, 214), new PointF(200, 262) }); g.FillPolygon(b, new[] { new PointF(562, 150), new PointF(490, 214), new PointF(568, 262) }); }
   // seams with running stitches
   using (var pen = new Pen(seam, 4) { DashPattern = new float[] { 3, 2.2f }, StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawArc(pen, 166, 168, 436, 340, 15, 150); g.DrawLine(pen, 384, 470, 384, 840); g.DrawArc(pen, 164, 180, 440, 330, 200, 140); }
   // button eyes with thread cross and shine
   foreach (var ex in new[] { 300f, 468f }) { using (var b = new SolidBrush(Color.FromArgb(255, 54, 40, 52))) g.FillEllipse(b, ex - 30, 310, 60, 60); using (var pen = new Pen(Color.FromArgb(255, 90, 72, 86), 4)) g.DrawEllipse(pen, ex - 22, 318, 44, 44); using (var pen = new Pen(thread, 4)) { g.DrawLine(pen, ex - 9, 331, ex + 9, 349); g.DrawLine(pen, ex + 9, 331, ex - 9, 349); } using (var gl = new SolidBrush(Color.FromArgb(170, 255, 255, 255))) g.FillEllipse(gl, ex - 22, 316, 18, 12); }
   // embroidered nose and mouth
   using (var b = new SolidBrush(Color.FromArgb(255, 226, 110, 130))) g.FillPolygon(b, new[] { new PointF(368, 388), new PointF(400, 388), new PointF(384, 406) });
   using (var pen = new Pen(Color.FromArgb(255, 120, 60, 70), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawLine(pen, 384, 406, 384, 420); g.DrawArc(pen, 352, 404, 32, 28, 10, 160); g.DrawArc(pen, 384, 404, 32, 28, 10, 160); }
   using (var pen = new Pen(Color.FromArgb(160, 150, 100, 90), 3) { DashPattern = new float[] { 2, 1.5f } }) { g.DrawLine(pen, 230, 400, 300, 404); g.DrawLine(pen, 230, 424, 300, 416); g.DrawLine(pen, 538, 400, 468, 404); g.DrawLine(pen, 538, 424, 468, 416); }
   using (var b = new SolidBrush(Color.FromArgb(80, 244, 140, 150))) { g.FillEllipse(b, 236, 410, 64, 32); g.FillEllipse(b, 468, 410, 64, 32); }
   // paw pads embroidered on the feet
   foreach (var fx in new[] { 220f, 548f }) using (var b = new SolidBrush(Color.FromArgb(255, 246, 170, 180))) { g.FillEllipse(b, fx - 20, 786, 40, 30); for (int k = -1; k <= 1; k++) g.FillEllipse(b, fx + k * 20 - 8, 762, 16, 16); }
   // heart patch sewn on the belly
   using (var p = new GraphicsPath()) { float hx = 384, hy = 640, s = 52; p.AddBezier(hx, hy + s * .9f, hx - s * 1.3f, hy + s * .05f, hx - s * .95f, hy - s * .95f, hx, hy - s * .35f); p.AddBezier(hx, hy - s * .35f, hx + s * .95f, hy - s * .95f, hx + s * 1.3f, hy + s * .05f, hx, hy + s * .9f); p.CloseFigure();
    using (var b = new SolidBrush(Color.FromArgb(255, 236, 150, 168))) g.FillPath(b, p); using (var pen = new Pen(Color.FromArgb(255, 255, 240, 240), 3) { DashPattern = new float[] { 2.5f, 2 } }) { var st = g.Save(); g.TranslateTransform(hx, hy); g.ScaleTransform(.82f, .82f); g.TranslateTransform(-hx, -hy); g.DrawPath(pen, p); g.Restore(st); } }
   // sewn-in fabric label on the side
   using (var b = new SolidBrush(Color.FromArgb(255, 250, 248, 240))) g.FillRectangle(b, 586, 640, 56, 70); using (var pen = new Pen(Color.FromArgb(255, 210, 120, 140), 3)) g.DrawRectangle(pen, 590, 646, 48, 58);
   using (var pen = new Pen(Color.FromArgb(255, 210, 120, 140), 3)) { g.DrawLine(pen, 598, 662, 630, 662); g.DrawLine(pen, 598, 676, 624, 676); g.DrawLine(pen, 598, 690, 628, 690); }
  });
  px.Save(path);
 }

 // Pastel gingham picnic cloth with thread texture and gentle folds.
 static void Picnic(string path) {
  int W = 941, H = 1672; var px = new Px(W, H); float cell = 58;
  for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
   int i = y * W + x; float wx = x + (float)Math.Sin(y * .004f) * 6, wy = y + (float)Math.Sin(x * .005f) * 5;
   bool bx = ((int)Math.Floor(wx / cell)) % 2 == 0, by = ((int)Math.Floor(wy / cell)) % 2 == 0; float k = (bx ? 1 : 0) + (by ? 1 : 0);
   float r = 1f, g = .96f, b = .95f; if (k == 1) { r = .98f; g = .82f; b = .85f; } if (k == 2) { r = .96f; g = .74f; b = .79f; }
   float thread = .94f + .06f * (float)(Math.Sin(x * 2.1) * Math.Sin(y * 2.1 + (x / 3 % 2))) + (Hash(x, y, 2) - .5f) * .04f; // weave
   float fold = 1 + .05f * (float)Math.Sin(x * .006f + y * .002f) + .06f * (Fbm(x * .002f, y * .0015f, 11) - .5f);
   float vig = 1 - .12f * (float)Math.Pow(Math.Max(Math.Abs(x / (float)W - .5f) * 2, 0), 3) - .1f * (float)Math.Pow(Math.Abs(y / (float)H - .5f) * 2, 3);
   float l = thread * fold * vig; px.Over(i, r * l, g * l, b * l, 1);
  }
  px.Save(path);
 }

 // Honey oak floorboards: staggered planks, flowing grain, knots, pores and a soft window sheen.
 static void Wood(string path) {
  int W = 941, H = 1672; var px = new Px(W, H); float plankW = 157; var rnd = new Random(12);
  int cols = (int)Math.Ceiling(W / plankW) + 1; var joints = new float[cols][]; var tones = new float[cols][];
  for (int c = 0; c < cols; c++) { var j = new System.Collections.Generic.List<float>(); float y0 = -(float)rnd.NextDouble() * 600; while (y0 < H) { j.Add(y0); y0 += 520 + (float)rnd.NextDouble() * 420; } j.Add(y0); joints[c] = j.ToArray(); tones[c] = new float[j.Count]; for (int k = 0; k < j.Count; k++) tones[c][k] = (float)rnd.NextDouble(); }
  for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
   int i = y * W + x; int c = (int)(x / plankW); float lx = x - c * plankW; int seg = 0; while (seg < joints[c].Length - 1 && y >= joints[c][seg + 1]) seg++;
   float ly = y - joints[c][seg]; float tone = tones[c][seg]; int seed = c * 31 + seg * 7;
   // grain: stretched noise warping a fine ring pattern along the plank
   float warp = Fbm(lx * .012f + seed, ly * .0018f, seed) * 9f + Fbm(lx * .04f, ly * .006f, seed + 3) * 1.5f;
   float rings = (float)Math.Sin((lx * .09f + warp) * 3.2f); float ring = Smooth(.2f, 1f, rings) * .55f + Smooth(-.6f, -1f, rings) * .2f;
   float pores = (Hash((int)(lx * 1.3f), (int)(ly / 3), seed) > .93f ? .07f : 0) + (Noise(lx * .8f, ly * .05f, seed + 9) - .5f) * .05f;
   // knot: occasional dark eye with swirling grain
   float kx = (Hash(seed, 1, 2) * .6f + .2f) * plankW, ky = Hash(seed, 2, 3) * 500 + 80; float kd = (float)Math.Sqrt((lx - kx) * (lx - kx) + (ly - ky) * (ly - ky) * .25f); float knot = Hash(seed, 3, 4) > .8f ? Smooth(16, 3, kd) * .38f + Smooth(48, 16, kd) * .05f * (1 + (float)Math.Sin(kd * .35f + warp)) : 0;
   float r = Lerp(.86f, .93f, tone), g = Lerp(.66f, .74f, tone), b = Lerp(.46f, .53f, tone);
   float dark = ring * .21f + pores + knot; r -= dark * .55f; g -= dark * .62f; b -= dark * .6f;
   // bevels between planks and at the butt joints
   float edgeX = Math.Min(lx, plankW - lx), edgeY = Math.Min(ly, (seg + 1 < joints[c].Length ? joints[c][seg + 1] : H) - y);
   float bevel = Smooth(3.5f, 0, Math.Min(edgeX, edgeY)); float lip = Smooth(7, 3.5f, edgeX) * (lx < plankW / 2 ? .05f : -.03f);
   float sheen = .1f * Smooth(.55f, 0, Math.Abs((x - W * .62f) / W + (y - H * .35f) / H * .4f)) * (.6f + .4f * Fbm(x * .004f, y * .004f, 77));
   float vig = 1 - .14f * (float)Math.Pow(Math.Abs(x / (float)W - .5f) * 2, 3) - .1f * (float)Math.Pow(Math.Abs(y / (float)H - .5f) * 2, 3);
   float l = vig * (1 - bevel * .45f + lip); px.Over(i, Clamp(r * l + sheen), Clamp(g * l + sheen * .9f), Clamp(b * l + sheen * .75f), 1);
  }
  px.Save(path);
 }
}
