"""Build OFL font subsets for the UI. Supply original TTFs as described in README."""
from pathlib import Path
from fontTools.ttLib import TTFont
from fontTools import subset
ROOT = Path(__file__).resolve().parent.parent
source = ROOT/'Local'/'Fonts'
dest = ROOT/'Assets'/'Resources'/'Fonts'
dest.mkdir(parents=True, exist_ok=True)
corpus = set(''.join(p.read_text('utf-8-sig') for p in (ROOT/'Assets'/'Scripts').glob('*.cs')))
corpus.update('0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz 汉字，、。！？「」“”《》·—…：￥（）％／#+- /.,!?%&<>:[]{}/')
corpus = {c for c in corpus if ord(c)>=32}

def pack(filename, family, chars):
    f=TTFont(source/filename)
    missing={c for c in chars if ord(c) not in f.getBestCmap()}
    print(family, len(chars), 'missing', ''.join(sorted(missing)))
    opts=subset.Options()
    opts.recalc_bounds=True
    opts.hinting=True
    opts.name_IDs=['*']
    opts.name_languages=['*']
    worker=subset.Subsetter(opts)
    worker.populate(text=''.join(sorted(chars)))
    worker.subset(f)
    table=f['name']
    replace={1:family,2:'Regular',3:family+'-Regular-1.0',4:family+' Regular',6:family+'-Regular',16:family,17:'Regular',18:family,21:family,22:'Regular',25:family}
    for n in list(table.names):
        if n.nameID in replace:
            table.setName(replace[n.nameID],n.nameID,n.platformID,n.platEncID,n.langID)
    f.save(dest/(family+'.ttf'))
    return missing
if pack('Wen.ttf','RiverPen',corpus): raise SystemExit('Add the missing glyphs or update the source text')
pack('Brush.ttf','RiverBrush',corpus)
