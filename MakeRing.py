# Optional rebuild of the original Visionboard artwork. Generated frames ship in assets.
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import math, functools, zlib, struct
g='#46ff9a'; white='#f0f7fc'; low='#99afc3'; amber='#ffc583'; muted='#628198'
@functools.lru_cache(None)
def font(sz,b=False):
 return ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),sz)
def txt(d,x,y,s,sz,col=white,b=False,a='lm',track=0):
 f=font(sz,b)
 if not track:d.text((x,y),s,fill=col,font=f,anchor=a);return
 r=sum(f.getlength(c) for c in s)+track*(len(s)-1)
 if a=='mm':x-=r/2
 if a=='rm':x-=r
 for c in s:d.text((x,y),c,fill=col,font=f,anchor='lm');x+=f.getlength(c)+track
def ln(d,pts,c,w=2): d.line(pts,fill=c,width=w,joint='curve')
def circle(d,x,y,r,c,stroke=0):
 box=(x-r,y-r,x+r,y+r)
 if stroke:d.ellipse(box,outline=c,width=stroke)
 else:d.ellipse(box,fill=c)
def ease(t):
 t=max(0,min(1,t));return t*t*(3-2*t)
@functools.lru_cache(160)
def ring(k,remaining,done):
 s=3; cx=cy=148*s; r=101*s
 im=Image.new('RGBA',(296*s,296*s));d=ImageDraw.Draw(im)
 circle(d,cx,cy,r+9*s,(5,18,29,218))
 circle(d,cx,cy,r+9*s,(185,245,235,54),s)
 circle(d,cx,cy,r+5*s,(104,158,166,80),10*s)
 z=Image.new('RGBA',im.size);q=ImageDraw.Draw(z)
 e=k*360/78-90
 q.arc((cx-r-5*s,cy-r-5*s,cx+r+5*s,cy+r+5*s),-90,e,fill=g,width=10*s)
 for a in [-90,e]:
  a=math.radians(a);circle(q,round(cx+r*math.cos(a)),round(cy+r*math.sin(a)),5*s,g)
 im=Image.alpha_composite(im,z.filter(ImageFilter.GaussianBlur(6*s)))
 im=Image.alpha_composite(im,z);d=ImageDraw.Draw(im)
 if not done:
  txt(d,cx,cy-13*s,('%.1f'% (remaining/10)),62*s,white,True,'mm')
  txt(d,cx,cy+38*s,'RECENTER',14*s,g,True,'mm',2*s)
 else:
  ln(d,[(cx-30*s,cy-3*s),(cx-9*s,cy+19*s),(cx+32*s,cy-22*s)],g,8*s)
 return im.resize((296,296),Image.Resampling.LANCZOS)

def bake():
 frames=[]
 for k in range(79):
  img=ring(k,math.ceil((78-k)/6),k==78)
  assert img.mode=='RGBA' and img.size==(296,296)
  frames.append(img.tobytes())
 groups=[zlib.compress(b"".join(frames[i:i+8]),6)[2:-4] for i in range(0,len(frames),8)]
 target=Path(__file__).parent/'assets'/'Ring.bin'
 with target.open('wb') as out:
  out.write(struct.pack('<10I',*(len(frame) for frame in groups)))
  for frame in groups:out.write(frame)
 print(target.stat().st_size,'bytes')
if __name__=='__main__':bake()
