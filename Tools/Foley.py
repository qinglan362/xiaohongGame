"""Non-musical UI foley. Deterministic paper, shutter, rain and wooden taps."""
import wave,random,math
from pathlib import Path
from array import array
folder = Path(__file__).resolve().parents[1]/'Assets'/'Resources'/'Audio'
folder.mkdir(exist_ok=True,parents=True)
rate=24000
rng=random.Random(453)
def make(name,seconds,amp,fn):
    pcm=array('h')
    one=two=0
    for i in range(int(rate*seconds)):
        t=i/rate
        noise=rng.uniform(-1,1)
        one+=.19*(noise-one)
        two+=.08*(one-two)
        sample=fn(t,noise,one,two)
        fade=min(1,t*400,(seconds-t)*100)
        pcm.append(int(32000*max(-.97,min(.97,amp*fade*sample))))
    with wave.open(str(folder/(name+'.wav')),'wb') as out:
        out.setparams((1,2,rate,len(pcm),'NONE',''))
        out.writeframes(pcm.tobytes())
def pulse(t,k,w):return math.exp(-((t-k)/w)**2)
def clack(t,offset,d=46):
    v=t-offset
    return 0 if v<0 else math.exp(-v*d)*math.sin(6.283*v*(510+1300*math.exp(-v*120)))
make('tap',.14,.55,lambda t,n,o,s:.4*clack(t,0,51)+o*.45*pulse(t,.008,.011)+s*pulse(t,.025,.018))
make('page',.44,.45,lambda t,n,o,s:(o-.55*s+.08*n)*(.5*pulse(t,.048,.024)+pulse(t,.15,.043)+.7*pulse(t,.23,.047)+.65*pulse(t,.312,.015))+.4*s*pulse(t,.2,.09))
make('shutter',.4,.55,lambda t,n,o,s:(o+.27*n)*(.8*pulse(t,.03,.02)+pulse(t,.102,.011)+.4*pulse(t,.17,.017))+.35*clack(t,.035)+.4*clack(t,.108)+.16*clack(t,.153))
make('wood',.29,.53,lambda t,n,o,s:1.35*s*pulse(t,.035,.034)+.39*clack(t,.012,30)+.23*clack(t,.064))
drops=[(rng.uniform(0,12),rng.uniform(.5,1.1)) for _ in range(104)]
env=[0.]*int(12*rate)
for when,gain in drops:
    for i in range(int(.13*rate)):
        j=(i+int(when*rate))%len(env)
        env[j]+=gain*math.exp(-i*65/rate)
make('rain',12,.34,lambda t,n,o,s:((o-s)*.78+.47*s+n*.07)+(o*.6+n*.2)*env[int(t*rate)])
make('walk',.22,.54,lambda t,n,o,s:1.25*s*pulse(t,.035,.022)+(.31*o+.29*s)*pulse(t,.1,.032)+.21*math.sin(t*663)*pulse(t,.038,.018))
