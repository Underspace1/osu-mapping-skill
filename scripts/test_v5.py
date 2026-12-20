import unittest, gzip, csv, json
from pathlib import Path
from tournoi import find
from styles import arrange
from voix import articulate,PRESETS

class V5(unittest.TestCase):
    def test_tournoi(self):
        r=find('DoubleTime',2026,bridges=1)
        self.assertTrue(any(x['effectiveBpm']==[267,267] for x in r))
    def test_holds(self):
        self.assertEqual(articulate('x.x.x.x.x.x.x.x.',{'holds':{'0':[[0,6]]}},0),'o------.x.x.x.x.')
        with self.assertRaises(ValueError):articulate('x.x.x.x.x.x.x.x.',{'holds':{'0':[[1,4]]}},0)
    def test_modes(self):
        p={'timing':[{'time':0,'bpm':170}],'sections':[{'rhythm':'x.x.'*4}]}
        result,_=arrange(p,{'diffs':[dict(source='mode:'+k,stars=5) for k in PRESETS]})
        self.assertEqual(len(result['targets']),12)
        self.assertEqual(result['targets'][0]['difficulty']['CS'],5)
        self.assertTrue(result['strictReview'])
        self.assertTrue(all(x['sections'][0]['rhythm']=='x.x.'*4 for x in result['targets']))
    def test_courtes(self):
        path=Path(__file__).resolve().parents[1]/'research/courtes.csv.gz'
        with gzip.open(path,'rt') as f:
            a=list(csv.DictReader(f));self.assertEqual(len(a),7723)
        self.assertTrue(all(30<=int(x['hits'])<100 for x in a))
