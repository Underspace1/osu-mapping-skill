import unittest
import numpy as np
from scipy.io.wavfile import write
from atelier import SR, analyse, compose

def demo():
    y=np.zeros(13*SR)
    for m,n,hz in [(0,1,440),(1,4,125),(2,16,220),(3,16,6000),(5,4,125)]:
        for i in range(n):
            t=np.arange(int(SR*(1.9 if n==1 else .09)))/SR
            start=round((1+2*m+2*i/n)*SR)
            y[start:start+len(t)]=(.15 if n==1 else .65)*np.sin(2*np.pi*hz*t)*np.exp(-t*(.25 if n==1 else 40))
    return y

class Test(unittest.TestCase):
    def setUp(self):
        self.b=analyse(demo(),120,1000)
    def test_roles(self):
        self.assertEqual([x['hypothese'] for x in self.b],['tenue','pulse','roulement','aigus','vide','pulse'])
    def test_choice(self):
        s=compose(self.b,'stream',{'2':{'choix':'spaced'}})
        self.assertEqual(s[2]['streamSpacing'],65)
        self.assertEqual(self.b[2]['chaine_cercles_max'],16)
        self.assertEqual(s[3]['rhythm'],'x...'*4)
        self.assertEqual(self.b[5]['echo'],1)
    def test_invalid(self):
        with self.assertRaises(ValueError):
            compose(self.b,'soft',{'1':{'grille':'o'*16}})
    def test_crossbar(self):
        compose(self.b,'aim',{'1':{'grille':'.'*13+'xxx'},'2':{'choix':'flow'}})
        self.assertEqual(self.b[2]['chaine_cercles_max'],19)

if __name__=='__main__':
    write('examples/atelier.wav',SR,(demo()*32767).astype('int16'))
    unittest.main()
