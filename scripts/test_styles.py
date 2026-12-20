import json, math, unittest, zipfile
from pathlib import Path
from unittest.mock import patch
import styles

class Styles(unittest.TestCase):
    def setUp(self):
        self.plan={'audio':'cible.mp3','timing':[{'time':123,'bpm':168}],
                   'sections':[{'rhythm':'o---|----|----|....'},{'rhythm':'xxxx'*4}]}
    def test_title(self):
        with patch.object(styles,'rows',return_value=[dict(title='Étoile',artist='A',version=v,creator='B',ar=9,hits=200,id=i) for i,v in enumerate(['Hard','Extra'])]):
            with self.assertRaisesRegex(ValueError,'2 résultats'):
                styles.select('map:etoile',9,168)
    def test_transfer(self):
        with patch.object(styles,'profile',return_value=dict(defaults={'jumpSpacing':180},metrics={'peak':5})):
            result,proof=styles.arrange(self.plan,{'diffs':[dict(stars=5,source='mapper:A',adapt=True),
                dict(stars=6,source='mapper:B',mode='steeltech')]})
        self.assertEqual(result['audio'],'cible.mp3')
        self.assertEqual(result['timing'],self.plan['timing'])
        a,b=[t['sections'] for t in result['targets']]
        self.assertEqual(a[0]['rhythm'],b[0]['rhythm'])
        self.assertNotEqual(a[1]['rhythm'],b[1]['rhythm'])
        self.assertEqual(b[1]['streamShape'],'cut')
        self.assertNotIn('jumpShape',self.plan['sections'][0])
    def test_lock(self):
        with self.assertRaisesRegex(ValueError,'verrouillée'):
            styles.arrange(self.plan,{'diffs':[dict(stars=4,source='mode:alt',lock=[0],edits={'0':{}})]})
    def test_demo(self):
        with zipfile.ZipFile(Path(__file__).resolve().parents[1]/'examples/Atelier-styles.osz') as z:
            self.assertIsNone(z.testzip())
            self.assertIn('atelier.wav',z.namelist())
            maps=[x for x in z.namelist() if x.endswith('.osu')]
            self.assertEqual(len(maps),4)
            signatures=set()
            for f in maps:
                text=z.read(f).decode('utf-8-sig')
                self.assertIn('AudioFilename: atelier.wav',text)
                pts=[tuple(map(int,l.split(',')[:3])) for l in text.split('[HitObjects]')[1].strip().splitlines()]
                signatures.add(tuple(pts))
                self.assertTrue(all(0<=x<=512 and 0<=y<=384 for x,y,t in pts))
                for a,b in zip(pts,pts[1:]):
                    self.assertLess(a[2],b[2])
                    if b[2]-a[2]==125:
                        self.assertLess(math.dist(a[:2],b[:2]),120)
            self.assertEqual(len(signatures),4)
