using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class RoomArt {
 static readonly Color Line = Color.FromArgb(255, 122, 80, 64);
 static Color C(int r, int g, int b, int a = 255) { return Color.FromArgb(a, r, g, b); }
 static Color Mix(Color a, Color b, float t) { return Color.FromArgb((int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t)); }
 static Color Light(Color c, float t) { return Mix(c, Color.White, t); }
 static Color Dark(Color c, float t) { return Mix(c, C(90, 50, 60), t); }

 static GraphicsPath RR(float x, float y, float w, float h, float r) {
  var p = new GraphicsPath(); r = Math.Min(r, Math.Min(w, h) / 2); float d = r * 2;
  p.AddArc(x, y, d, d, 180, 90); p.AddArc(x + w - d, y, d, d, 270, 90); p.AddArc(x + w - d, y + h - d, d, d, 0, 90); p.AddArc(x, y + h - d, d, d, 90, 90); p.CloseFigure(); return p;
 }
 static GraphicsPath El(float x, float y, float w, float h) { var p = new GraphicsPath(); p.AddEllipse(x, y, w, h); return p; }
 static GraphicsPath Poly(params float[] xy) { var p = new GraphicsPath(); var pts = new PointF[xy.Length / 2]; for (int i = 0; i < pts.Length; i++) pts[i] = new PointF(xy[i * 2], xy[i * 2 + 1]); p.AddPolygon(pts); return p; }

 // Painted fill: vertical gradient light->base->shade plus soft top highlight band.
 static void Fill(Graphics g, GraphicsPath p, Color baseColor, float light = .35f, float shade = .25f) {
  var b = p.GetBounds(); if (b.Height < 1) return;
  using (var br = new LinearGradientBrush(new RectangleF(b.X, b.Y - 1, b.Width, b.Height + 2), Light(baseColor, light), Dark(baseColor, shade), 90f)) {
   var blend = new ColorBlend(3); blend.Colors = new[] { Light(baseColor, light), baseColor, Dark(baseColor, shade) }; blend.Positions = new[] { 0f, .45f, 1f }; br.InterpolationColors = blend; g.FillPath(br, p);
  }
 }
 static void Flat(Graphics g, GraphicsPath p, Color c) { using (var br = new SolidBrush(c)) g.FillPath(br, p); }
 static void Stroke(Graphics g, GraphicsPath p, float w = 6, Color? col = null) { using (var pen = new Pen(col ?? Line, w) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawPath(pen, p); }
 static void Shape(Graphics g, GraphicsPath p, Color c, float w = 6, float light = .35f, float shade = .25f) { Fill(g, p, c, light, shade); Stroke(g, p, w); }
 static void Gloss(Graphics g, float x, float y, float w, float h, int a = 110) { using (var p = El(x, y, w, h)) using (var br = new PathGradientBrush(p) { CenterColor = C(255, 255, 255, a), SurroundColors = new[] { C(255, 255, 255, 0) } }) g.FillPath(br, p); }
 static void Glow(Graphics g, float cx, float cy, float rx, float ry, Color c) { using (var p = El(cx - rx, cy - ry, rx * 2, ry * 2)) using (var br = new PathGradientBrush(p) { CenterColor = c, SurroundColors = new[] { Color.FromArgb(0, c) } }) g.FillPath(br, p); }
 static void Shadow(Graphics g, float cx, float cy, float rx, float ry, int a = 70) { Glow(g, cx, cy, rx, ry, C(110, 70, 70, a)); }
 static void Line2(Graphics g, float x1, float y1, float x2, float y2, float w, Color c) { using (var pen = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(pen, x1, y1, x2, y2); }
 static void Bez(Graphics g, float w, Color c, params float[] v) { using (var pen = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7]); }
 static void Paw(Graphics g, float cx, float cy, float s, Color c) {
  using (var br = new SolidBrush(c)) { g.FillEllipse(br, cx - s * .55f, cy - s * .2f, s * 1.1f, s * .85f); float[] tx = { -.62f, -.22f, .22f, .62f }, ty = { -.45f, -.78f, -.78f, -.45f }; for (int i = 0; i < 4; i++) g.FillEllipse(br, cx + tx[i] * s - s * .19f, cy + ty[i] * s - s * .22f, s * .38f, s * .44f); }
 }
 static GraphicsPath Heart(float cx, float cy, float s) {
  var p = new GraphicsPath(); p.AddBezier(cx, cy + s * .9f, cx - s * 1.3f, cy + s * .05f, cx - s * .95f, cy - s * .95f, cx, cy - s * .35f); p.AddBezier(cx, cy - s * .35f, cx + s * .95f, cy - s * .95f, cx + s * 1.3f, cy + s * .05f, cx, cy + s * .9f); p.CloseFigure(); return p;
 }
 static void Sparkle(Graphics g, float cx, float cy, float s, Color c) { using (var p = Poly(cx, cy - s, cx + s * .22f, cy - s * .22f, cx + s, cy, cx + s * .22f, cy + s * .22f, cx, cy + s, cx - s * .22f, cy + s * .22f, cx - s, cy, cx - s * .22f, cy - s * .22f)) Flat(g, p, c); }

 static readonly Color Lav = C(190, 158, 228), Pink = C(246, 168, 186), Mint = C(168, 216, 186), Cream = C(255, 243, 226), Wood = C(224, 168, 108), Wood2 = C(196, 136, 84), Gold = C(246, 204, 120);

 static void Save(string dir, string name, int w, int h, Action<Graphics> draw) {
  using (var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb)) {
   using (var g = Graphics.FromImage(bmp)) { g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.CompositingQuality = CompositingQuality.HighQuality; g.Clear(Color.Transparent); draw(g); }
   bmp.Save(Path.Combine(dir, name + ".png"), ImageFormat.Png);
  }
 }

 public static void Run(string dir) {
  Directory.CreateDirectory(dir);

  Save(dir, "Rug", 640, 300, g => {
   using (var o = El(14, 22, 612, 256)) { Flat(g, o, C(150, 110, 120, 40)); }
   using (var o = El(10, 12, 620, 260)) Shape(g, o, Lav, 6, .3f, .15f);
   using (var m = El(46, 34, 548, 216)) Shape(g, m, Cream, 4, .2f, .1f);
   using (var i = El(92, 58, 456, 168)) Shape(g, i, Pink, 4, .35f, .1f);
   for (int k = 0; k < 28; k++) { double a = k / 28.0 * Math.PI * 2; float x = 320 + (float)Math.Cos(a) * 288, y = 142 + (float)Math.Sin(a) * 118; using (var d = El(x - 6, y - 6, 12, 12)) Flat(g, d, Light(Lav, .55f)); }
   Paw(g, 230, 146, 46, Light(Pink, .55f)); Paw(g, 320, 128, 52, C(255, 255, 255, 200)); Paw(g, 412, 146, 46, Light(Pink, .55f));
   Gloss(g, 160, 50, 220, 40, 60);
  });

  Save(dir, "Lamp", 300, 640, g => {
   Glow(g, 150, 170, 150, 170, C(255, 226, 150, 110));
   Shadow(g, 150, 612, 90, 18);
   using (var b = El(70, 580, 160, 44)) Shape(g, b, Wood2);
   using (var pole = RR(140, 250, 20, 345, 10)) Shape(g, pole, Wood, 5);
   using (var knot = El(124, 420, 52, 30)) Shape(g, knot, Wood, 5);
   Glow(g, 150, 262, 70, 40, C(255, 245, 190, 230));
   var shade = new GraphicsPath(); shade.AddLine(98, 70, 202, 70); shade.AddLine(202, 70, 262, 240);
   for (int i = 0; i < 6; i++) { float x1 = 262 - i * 37.3f; shade.AddArc(x1 - 37.3f, 222, 37.3f, 36, 0, 180); }
   shade.AddLine(38, 240, 98, 70); shade.CloseFigure(); Shape(g, shade, Pink, 7, .35f, .2f);
   using (var band = Poly(84, 108, 216, 108, 222, 126, 78, 126)) Flat(g, band, C(255, 255, 255, 120));
   using (var top = El(94, 58, 112, 24)) Shape(g, top, Light(Pink, .3f), 5);
   Gloss(g, 82, 120, 46, 100, 120);
   for (int i = 0; i < 3; i++) Sparkle(g, 60 + i * 90, 180 + (i % 2) * 18, 9, C(255, 255, 255, 200));
  });

  Save(dir, "Plant", 420, 440, g => { g.TranslateTransform(50, 0);
   Shadow(g, 160, 420, 110, 18);
   Color leaf = C(126, 190, 120);
   float[,] L = { { 160, 210, -90, 150 }, { 120, 220, -125, 140 }, { 200, 220, -55, 140 }, { 100, 255, -150, 105 }, { 220, 255, -30, 105 }, { 140, 235, -105, 160 }, { 180, 235, -75, 160 } };
   for (int i = 0; i < L.GetLength(0); i++) {
    var st = g.Save(); g.TranslateTransform(L[i, 0], L[i, 1]); g.RotateTransform(L[i, 2] + 90);
    using (var p = new GraphicsPath()) { float len = L[i, 3]; p.AddBezier(0, 0, -34, -len * .35f, -26, -len * .8f, 0, -len); p.AddBezier(0, -len, 26, -len * .8f, 34, -len * .35f, 0, 0); p.CloseFigure(); Shape(g, p, i % 2 == 0 ? leaf : Light(leaf, .15f), 5, .3f, .3f); Line2(g, 0, -6, 0, -len + 14, 3, C(90, 150, 95)); }
    g.Restore(st);
   }
   float[,] fl = { { 112, 62 }, { 160, 44 }, { 208, 62 } };
   for (int i = 0; i < 3; i++) { Line2(g, fl[i, 0], fl[i, 1] + 30, 160, 230, 4, C(100, 160, 100)); for (int k = 0; k < 5; k++) using (var d = El(fl[i, 0] - 11 + (k % 2) * 6, fl[i, 1] + k * 11, 16, 14)) Shape(g, d, Lav, 2.5f, .4f, .1f); }
   using (var pot = new GraphicsPath()) { pot.AddLine(70, 280, 250, 280); pot.AddBezier(250, 280, 246, 360, 236, 400, 210, 412); pot.AddLine(210, 412, 110, 412); pot.AddBezier(110, 412, 84, 400, 74, 360, 70, 280); pot.CloseFigure(); Shape(g, pot, Cream, 6, .2f, .18f); }
   using (var rim = RR(58, 262, 204, 40, 18)) Shape(g, rim, Light(Pink, .2f), 6);
   using (var band = new GraphicsPath()) { for (int i = 0; i < 5; i++) band.AddEllipse(86 + i * 32, 326, 22, 22); Flat(g, band, Light(Lav, .35f)); }
   Paw(g, 160, 368, 22, Pink);
   Gloss(g, 88, 296, 40, 90, 120);
  });

  Save(dir, "Aquarium", 560, 560, g => {
   Shadow(g, 280, 540, 250, 20);
   using (var stand = RR(60, 400, 440, 70, 16)) Shape(g, stand, Wood, 6);
   using (var leg1 = RR(82, 460, 34, 80, 10)) Shape(g, leg1, Wood2, 6);
   using (var leg2 = RR(444, 460, 34, 80, 10)) Shape(g, leg2, Wood2, 6);
   using (var drawer = RR(200, 418, 160, 34, 10)) Shape(g, drawer, Light(Wood, .2f), 4);
   Paw(g, 280, 440, 12, Wood2);
   using (var tank = RR(76, 90, 408, 316, 30)) {
    using (var br = new LinearGradientBrush(new RectangleF(76, 90, 408, 316), C(190, 236, 240), C(110, 186, 214), 90f)) g.FillPath(br, tank);
    using (var sand = new GraphicsPath()) { sand.AddBezier(80, 360, 200, 330, 330, 372, 480, 346); sand.AddLine(480, 346, 480, 402); sand.AddLine(480, 402, 80, 402); sand.CloseFigure(); var cl = g.Clip; g.SetClip(tank); Fill(g, sand, C(244, 218, 170), .2f, .1f);
      for (int i = 0; i < 4; i++) { float x = 130 + i * 95; Bez(g, 10, C(110, 182, 120), x, 380, x - 28, 300, x + 28, 260, x - 6, 200 - (i % 2) * 40); }
      using (var rock = El(330, 340, 70, 44)) Shape(g, rock, C(196, 186, 210), 4);
      g.Clip = cl; }
    Stroke(g, tank, 7);
   }
   Action<float, float, float, Color, bool> fish = (x, y, s, c, left) => {
    var st = g.Save(); g.TranslateTransform(x, y); if (left) g.ScaleTransform(-1, 1);
    using (var tail = Poly(-s * .8f, 0, -s * 1.35f, -s * .5f, -s * 1.3f, s * .5f)) Shape(g, tail, Dark(c, .1f), 4);
    using (var body = El(-s, -s * .62f, s * 2, s * 1.24f)) Shape(g, body, c, 4, .4f, .2f);
    using (var eye = El(s * .38f, -s * .22f, s * .3f, s * .3f)) Flat(g, eye, Line);
    Gloss(g, -s * .5f, -s * .5f, s, s * .4f, 140); g.Restore(st);
   };
   fish(210, 190, 36, C(250, 160, 100), false); fish(370, 260, 28, C(250, 196, 110), true); fish(160, 300, 22, Pink, false);
   for (int i = 0; i < 6; i++) using (var bub = El(420 - (i % 2) * 14, 280 - i * 30, 12 + i % 3 * 4, 12 + i % 3 * 4)) Stroke(g, bub, 3, C(255, 255, 255, 220));
   using (var hi = RR(98, 112, 26, 220, 13)) Flat(g, hi, C(255, 255, 255, 90));
   using (var lid = RR(62, 70, 436, 34, 14)) Shape(g, lid, Wood, 6);
  });

  Save(dir, "Shelves", 540, 560, g => {
   float[,] s = { { 20, 120 }, { 220, 270 }, { 40, 420 } };
   for (int i = 0; i < 3; i++) {
    float x = s[i, 0], y = s[i, 1];
    using (var br = Poly(x + 30, y + 30, x + 70, y + 30, x + 40, y + 80)) Shape(g, br, Wood2, 5);
    using (var br2 = Poly(x + 230, y + 30, x + 270, y + 30, x + 260, y + 80)) Shape(g, br2, Wood2, 5);
    using (var plank = RR(x, y, 300, 38, 12)) Shape(g, plank, Wood, 6);
    using (var pad = RR(x + 16, y - 24, 268, 32, 16)) Shape(g, pad, i == 1 ? Mint : Lav, 5, .35f, .1f);
   }
   using (var ball = El(220, 36, 60, 60)) Shape(g, ball, Pink, 5); Line2(g, 250, 40, 250, 6, 4, Line);
   using (var pot = RR(256, 196, 56, 50, 12)) Shape(g, pot, Cream, 4);
   for (int i = 0; i < 3; i++) using (var lf = El(252 + i * 18, 168 - (i % 2) * 10, 22, 36)) Shape(g, lf, C(126, 190, 120), 3);
  });

  Save(dir, "Tunnel", 640, 320, g => {
   Shadow(g, 330, 292, 290, 22);
   using (var body = RR(110, 60, 500, 220, 110)) {
    Fill(g, body, Lav, .3f, .25f);
    var cl = g.Clip; g.SetClip(body); for (int i = 0; i < 9; i++) using (var ring = El(140 + i * 56, 50, 40, 240)) Flat(g, ring, C(255, 244, 232, 150)); g.Clip = cl;
    Stroke(g, body, 6);
   }
   using (var mouth = El(60, 56, 120, 228)) Shape(g, mouth, Light(Lav, .2f), 6);
   using (var hole = El(80, 78, 84, 184)) { using (var br = new LinearGradientBrush(new RectangleF(80, 78, 84, 184), C(70, 46, 70), C(120, 86, 120), 0f)) g.FillPath(br, hole); Stroke(g, hole, 4); }
   Bez(g, 4, Line, 420, 66, 430, 120, 400, 150, 410, 180);
   using (var pom = El(388, 170, 44, 44)) Shape(g, pom, Pink, 5);
   Gloss(g, 200, 76, 300, 40, 90);
  });

  Save(dir, "Painting", 360, 420, g => {
   using (var cord = new GraphicsPath()) { cord.AddLine(120, 70, 180, 22); cord.AddLine(180, 22, 240, 70); Stroke(g, cord, 4); }
   using (var frame = RR(20, 60, 320, 340, 34)) Shape(g, frame, Gold, 7, .35f, .3f);
   using (var mat = RR(50, 90, 260, 280, 22)) Shape(g, mat, Cream, 4, .1f, .05f);
   using (var art = RR(70, 110, 220, 240, 18)) { using (var br = new LinearGradientBrush(new RectangleF(70, 110, 220, 240), C(255, 214, 222), C(206, 186, 238), 90f)) g.FillPath(br, art); Stroke(g, art, 4); }
   Glow(g, 180, 210, 80, 60, C(255, 255, 255, 120));
   Color fur = C(250, 184, 120);
   using (var body = El(110, 250, 140, 110)) Shape(g, body, fur, 5);
   using (var e1 = Poly(128, 190, 132, 130, 172, 168)) Shape(g, e1, fur, 5);
   using (var e2 = Poly(232, 190, 228, 130, 188, 168)) Shape(g, e2, fur, 5);
   using (var head = El(118, 150, 124, 104)) Shape(g, head, fur, 5);
   using (var i1 = Poly(138, 178, 140, 146, 160, 168)) Flat(g, i1, Pink);
   using (var i2 = Poly(222, 178, 220, 146, 200, 168)) Flat(g, i2, Pink);
   Bez(g, 4, Line, 148, 200, 154, 192, 162, 192, 168, 200); Bez(g, 4, Line, 192, 200, 198, 192, 206, 192, 212, 200);
   using (var nose = Heart(180, 212, 7)) Flat(g, nose, C(232, 120, 140));
   using (var c1 = El(134, 212, 22, 12)) Flat(g, c1, C(250, 140, 160, 120)); using (var c2 = El(204, 212, 22, 12)) Flat(g, c2, C(250, 140, 160, 120));
   using (var h = Heart(250, 140, 14)) Flat(g, h, C(255, 255, 255, 200)); using (var h2 = Heart(104, 300, 10)) Flat(g, h2, C(255, 255, 255, 170));
   using (var bowL = Poly(180, 62, 140, 40, 144, 86)) Shape(g, bowL, Pink, 4); using (var bowR = Poly(180, 62, 220, 40, 216, 86)) Shape(g, bowR, Pink, 4); using (var k = El(168, 50, 24, 24)) Shape(g, k, Pink, 4);
  });

  Save(dir, "BoxHouse", 440, 440, g => {
   Shadow(g, 220, 418, 190, 20);
   Color card = C(226, 182, 130);
   using (var side = Poly(330, 190, 410, 150, 410, 360, 330, 404)) Shape(g, side, Dark(card, .15f), 6);
   using (var front = RR(40, 190, 292, 214, 10)) Shape(g, front, card, 6, .2f, .15f);
   using (var roof1 = Poly(28, 200, 186, 70, 344, 200)) Shape(g, roof1, Light(card, .1f), 6);
   using (var roof2 = Poly(186, 70, 270, 34, 420, 156, 344, 200)) Shape(g, roof2, Dark(card, .05f), 6);
   using (var tape = Poly(170, 84, 202, 84, 202, 190, 170, 190)) Flat(g, tape, C(255, 240, 210, 150));
   using (var door = new GraphicsPath()) { door.AddArc(140, 270, 100, 100, 180, 180); door.AddLine(240, 320, 240, 404); door.AddLine(240, 404, 140, 404); door.CloseFigure(); using (var br = new LinearGradientBrush(new RectangleF(140, 270, 100, 134), C(90, 56, 60), C(140, 96, 90), 90f)) g.FillPath(br, door); Stroke(g, door, 5); }
   using (var win = El(68, 230, 52, 52)) { Flat(g, win, C(110, 70, 70)); Stroke(g, win, 5); }
   using (var h = Heart(286, 250, 18)) Shape(g, h, Pink, 4);
   Bez(g, 4, Line, 60, 360, 80, 352, 96, 368, 116, 360); Bez(g, 4, Line, 260, 350, 280, 342, 296, 358, 316, 350);
   Gloss(g, 60, 200, 120, 40, 80);
  });

  Save(dir, "Basket", 460, 320, g => {
   Shadow(g, 230, 294, 210, 20);
   Color wicker = C(214, 164, 104);
   using (var cushion = El(60, 46, 340, 120)) Shape(g, cushion, Mint, 6, .35f, .15f);
   Paw(g, 230, 104, 24, Light(Mint, .5f));
   using (var body = new GraphicsPath()) {
    body.AddBezier(30, 120, 30, 250, 120, 296, 230, 296); body.AddBezier(230, 296, 340, 296, 430, 250, 430, 120); body.AddBezier(430, 120, 380, 150, 80, 150, 30, 120); body.CloseFigure();
    Fill(g, body, wicker, .25f, .25f); var cl = g.Clip; g.SetClip(body);
    for (int i = 0; i < 16; i++) Bez(g, 4, C(176, 120, 72, 200), 20 + i * 28, 120, 30 + i * 28, 200, 20 + i * 28, 250, 34 + i * 28, 300);
    for (int r = 0; r < 5; r++) for (int i = 0; i < 16; i++) using (var w = El(24 + i * 28 + (r % 2) * 14, 146 + r * 30, 24, 16)) Flat(g, w, C(240, 200, 140, 150));
    g.Clip = cl; Stroke(g, body, 6);
   }
   using (var rim = new GraphicsPath()) { rim.AddEllipse(22, 98, 416, 52); using (var pen = new Pen(Line, 30)) { } }
   using (var pen = new Pen(Dark(wicker, .1f), 22) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(pen, 30, 80, 400, 80, 0, 180);
   using (var pen = new Pen(Light(wicker, .25f), 8) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(pen, 34, 78, 392, 80, 10, 160);
   using (var blanket = Poly(300, 130, 400, 120, 420, 210, 350, 236)) Shape(g, blanket, Pink, 5, .3f, .15f);
   for (int i = 0; i < 3; i++) Line2(g, 330 + i * 24, 140 - i * 3, 352 + i * 22, 226 - i * 8, 3, C(255, 255, 255, 140));
  });

  Save(dir, "Mouse", 300, 220, g => {
   Shadow(g, 140, 196, 110, 14);
   Bez(g, 6, Pink, 40, 150, 0, 140, 10, 80, 50, 70);
   Color felt = C(198, 190, 214);
   using (var body = new GraphicsPath()) { body.AddBezier(40, 160, 40, 70, 160, 50, 270, 140); body.AddBezier(270, 140, 230, 180, 120, 190, 40, 160); body.CloseFigure(); Shape(g, body, felt, 6); }
   using (var ear = El(150, 50, 64, 64)) Shape(g, ear, felt, 6); using (var inner = El(164, 64, 36, 36)) Flat(g, inner, Pink);
   using (var eye = El(222, 112, 13, 13)) Flat(g, eye, Line); using (var nose = El(262, 132, 16, 16)) Flat(g, nose, C(232, 120, 140));
   for (int i = 0; i < 6; i++) Line2(g, 70 + i * 24, 150 - (i % 2) * 2, 80 + i * 24, 152, 3, C(255, 255, 255, 180));
   Gloss(g, 80, 80, 110, 40, 90);
  });

  Save(dir, "Heart", 128, 128, g => { using (var h = Heart(64, 60, 46)) Shape(g, h, C(250, 130, 160), 5, .45f, .1f); Gloss(g, 30, 30, 34, 24, 170); });

  Save(dir, "Comfort", 160, 160, g => {
   using (var h = RR(18, 56, 124, 90, 20)) Shape(g, h, Cream, 6, .1f, .15f);
   using (var roof = Poly(6, 66, 80, 10, 154, 66)) Shape(g, roof, Pink, 6);
   using (var hh = Heart(80, 100, 22)) Shape(g, hh, C(250, 130, 160), 4);
  });
 }
}

