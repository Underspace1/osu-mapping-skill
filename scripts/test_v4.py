from pathlib import Path
from tempfile import TemporaryDirectory
import unittest,zipfile,json
from charge import settings
from lecture import audit
from medley import extract,RATE
import numpy as np
root=Path(__file__).resolve().parents[1]
class V4(unittest.TestCase):
    def test_stats(self):
        a=settings(9,8,5,4,180)
        self.assertEqual(a['tapsPerSecond'],12)
        self.assertEqual(a['radius'],36.48)
        self.assertEqual(settings(9,8,5,4,180,1.5)['preemptMs'],400)
    def test_auto(self):
        y=np.zeros((RATE*4,2))
        y[RATE*2:]=.25
        t,p=extract(y,dict(offsetMs=0,bars=1,bpm=120,phraseBars=1))
        self.assertEqual(t,2*RATE)
        self.assertEqual(len(p),2*RATE)
        with self.assertRaises(ValueError):extract(y,dict(startMs=3000,bars=1,bpm=120))
    def test_mix(self):
        with zipfile.ZipFile(root/'examples/Lignes-de-nuit.osz') as z, TemporaryDirectory() as d:
            self.assertIsNone(z.testzip())
            p=Path(d)/'demo.osu';p.write_bytes(z.read('mix.osu'));m=audit(p)
            self.assertEqual(m['bridges'],3)
            self.assertEqual(m['longest']['n'],33)
            self.assertEqual(m['spinners'][0]['recovery'],1000)
            self.assertEqual(m['redPoints'],3)
            sb=z.read(next(x for x in z.namelist() if x.endswith('.osb')))
            self.assertIn(b'HitSoundFinish',sb)
            self.assertIn('orbit.png',z.namelist())
            self.assertTrue(z.read('mix.ogg').startswith(b'OggS'))
    def test_corpus(self):
        rows=json.loads((root/'research/chronologie.json').read_text(encoding='utf8'))
        self.assertEqual(len({x['id'] for x in rows}),196)
        self.assertEqual(sum(r['bridges'] for r in rows if r['era']=='recent'),214)
