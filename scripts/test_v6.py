import unittest,tempfile,zipfile
from pathlib import Path
from brief import derive
from retouche import write_revision,select
from fonds import search,pick
E=Path(__file__).resolve().parents[1]/'examples'
class Dialogue(unittest.TestCase):
 def test_negation(self):
    d=derive('Une 5★ fluide sans jumps')
    self.assertEqual(d['pistes'],['slider-flow'])
    self.assertIn('sans jumps',d['proposition']['contraintes'])
 def test_target(self):
    d=derive('Resserre les jumps de 0:16.833 à 0:19.500, garde les streams')
    self.assertEqual((d['cible'],d['passage']),('jumps',[16833,19500]))
 def test_questions(self):
    self.assertTrue(derive('tech ou flow 5★')['questions'])
    self.assertFalse(derive('tech ou flow 5★',{'mode':'tech'})['questions'])
 def test_spread(self):
    self.assertEqual([x['stars'] for x in derive('3 diffs de 4 à 6 étoiles façon Sotarks, Monstrata et DeviousPanda')['proposition']['diffs']],[4,5,6])
 def test_revision(self):
    f=E/'Quatre-lectures.osz'
    with tempfile.TemporaryDirectory() as tmp:
        out=Path(tmp)/'r'
        write_revision(f,out,'spaced-stream',16833,19500,'resserrer','streams',.2,None)
        self.assertEqual(f.read_bytes(),(out/'original.osz').read_bytes())
        name,_=select(f.read_bytes(),'.osz','spaced-stream')
        with zipfile.ZipFile(f) as z,zipfile.ZipFile(out/'A.osz') as a:
            for n in z.namelist():
                if n!=name:self.assertEqual(z.read(n),a.read(n))
            def objects(src):return src.read(name).split(b'[HitObjects]')[1].strip().splitlines()
            before,after=objects(z),objects(a)
            self.assertNotEqual(before,after)
            for x,y in zip(before,after,strict=True):
                if x!=y:
                    self.assertTrue(16833<=int(x.split(b',')[2])<=19500)
                    self.assertEqual(x.split(b',')[2:],y.split(b',')[2:])
 def test_gallery(self):
    with tempfile.TemporaryDirectory() as tmp:
        out=Path(tmp)/'g'
        search(None,out,['local'],E/'fonds',2)
        pick(out,1)
        self.assertTrue((out/'fond-1.jpg').exists())
