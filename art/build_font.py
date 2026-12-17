"""Rebuild the bundled Latin font with 'uv run --with fonttools build_font.py'.
Adapted from Gaegu Bold, Copyright 2018 The Gaegu Project Authors, SIL OFL 1.1.
This step is optional. compiler.cmd uses the prebuilt font.
"""
from pathlib import Path
import unicodedata
from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.transformPen import TransformPen

here = Path(__file__).parent
face = TTFont(here / "GaeguBold.ttf", recalcTimestamp=False)
options = subset.Options()
options.name_IDs = ["*"]
subsetter = subset.Subsetter(options)
subsetter.populate(unicodes=[*range(32,127),0x2018,0x2019,0x201C,0x201D])
subsetter.subset(face)
glyphs, metrics = face["glyf"], face["hmtx"]
cmap = face.getBestCmap()

def add(char, pen, width):
    key = cmap.get(ord(char), "uni%04X" % ord(char))
    shape = pen.glyph()
    glyphs[key] = shape
    shape.recalcBounds(glyphs)
    metrics[key] = (width,shape.xMin)
    for table in face["cmap"].tables:
        if table.isUnicode():
            table.cmap[ord(char)] = key

def stroke(p, x, y, dx, dy, radius):
    # Rounded stroke with a small taper at the end.
    length = (dx*dx + dy*dy)**.5
    u,v = radius*dx/length,radius*dy/length
    X,Y = x+dx,y+dy
    p.moveTo((x-v,y+u))
    p.lineTo((X-v*1.12,Y+u*1.12))
    p.qCurveTo((X+u*1.9,Y+v*1.9),(X+v*1.12,Y-u*1.12))
    p.lineTo((x+v,y-u))
    p.qCurveTo((x-u*1.85,y-v*1.85),(x-v,y+u))
    p.closePath()

for char in "áàâäéèêëîïôöùûüÿçÁÀÂÄÉÈÊËÎÏÔÖÙÛÜŸÇ":
    base, accent = unicodedata.normalize("NFD",char)
    key=cmap[ord(base)]
    g=glyphs[key]
    p=TTGlyphPen(None)
    if base=="i":
        # The circumflex or diaeresis replaces the dot.
        stroke(p,144,63,-7,221,51)
        y=416
    else:
        g.draw(p,glyphs)
        y=g.yMax + (68 if base.isupper() else 92)
    x=(g.xMin+g.xMax)//2
    h=78 if base.isupper() else 99
    if accent=="\u0301": stroke(p,x-38,y,114,h,41)
    elif accent=="\u0300": stroke(p,x+36,y,-116,h,41)
    elif accent=="\u0302":
        stroke(p,x-99,y,103,h,36)
        stroke(p,x+4,y+h,93,-h,36)
    elif accent=="\u0308":
        stroke(p,x-84,y+17,4,14,47)
        stroke(p,x+85,y+21,-2,14,47)
    elif accent=="\u0327":
        p.moveTo((x-30,18))
        p.lineTo((x-54,-55))
        p.qCurveTo((x-59,-78),(x-28,-79))
        p.qCurveTo((x+77,-91),(x-49,-127))
        p.qCurveTo((x-96,-157),(x-47,-185))
        p.qCurveTo((x+90,-182),(x+84,-94))
        p.qCurveTo((x+82,-49),(x+14,-35))
        p.lineTo((x+38,18))
        p.closePath()
    add(char,p,metrics[key][0])

# Gaegu's curly apostrophe has a full-width advance. Fit it between Latin letters.
for c in "’‘":
    g=glyphs[cmap[ord(c)]]
    p=TTGlyphPen(None)
    g.draw(TransformPen(p,(.85,0,0,.81,47-.85*g.xMin,0)),glyphs)
    add(c,p,214)
p=TTGlyphPen(None)
stroke(p,102,91,285,267,43)
stroke(p,114,363,269,-278,43)
add("×",p,492)

names={1:"Encre FR",2:"Bold",3:"Encre FR Bold 1.0",4:"Encre FR Bold",6:"EncreFR-Bold"}
for record in face["name"].names:
    if record.nameID in names:
        record.string=names[record.nameID].encode(record.getEncoding())
face["OS/2"].recalcUnicodeRanges(face)
face.save(here / "EncreFR.ttf")
