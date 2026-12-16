# Blender 5.3.1. Generate in transient mesh datablocks only.
import bpy,bmesh,math,struct,os
from mathutils import Vector,Matrix
from math import sin,cos,pi
root='D:/Pixel-Path-3D-AI/'
assert not bpy.data.filepath or bpy.data.filepath.replace('\\','/').startswith(root)
draw={}
def start(name):
 global faces
 faces=draw.setdefault(name,[])
def emit(mesh,c):
 mesh.calc_loop_triangles()
 for tri in mesh.loop_triangles:
  # Blender x right, y forward, z up. Reverse winding for Unity.
  faces.append((c,[(v.x,v.z,v.y) for v in (mesh.vertices[i].co for i in reversed(tri.vertices[:]))]))
 bpy.data.meshes.remove(mesh)
def drum(name,c,r,b,t,ri=0,n=96,bevel=.004):
 start(name)
 k=min(bevel,(t-b)*.32,(r-ri)*.25)
 rings=[(ri,b),(r-k,b),(r,b+k),(r,t-k),(r-k,t),(ri,t)]
 verts=[(x*sin(i*2*pi/n),x*cos(i*2*pi/n),z) for x,z in rings for i in range(n)]
 quads=[]
 for j in range(len(rings)):
  for i in range(n):
   a=i+j*n;d=(i+1)%n+j*n
   quads.append((a,(a+n)%len(verts),(d+n)%len(verts),d))
 m=bpy.data.meshes.new('T15 section')
 m.from_pydata(verts,[],quads)
 emit(m,c)
# 14-18 light strips, 19-25 tinted prop finishes, 26 wall, 27 floor.
drum('Shell/Obsidian floor',27,3.8,-.08,0)
drum('Shell/Ceiling',3,3.8,3.62,3.72)
drum('Shell/Wall facets',26,3.79,0,3.64,3.7,32)
for z in [.07,3.54]:
 drum('Shell/Perimeter light '+str(z),14,3.72,z,z+.016,3.656)
 drum('Shell/Perimeter reveal '+str(z),3,3.73,z-.027,z+.043,3.665)
drum('Shell/Overhead lens',17,.29,3.485,3.55)
drum('Shell/Spot housing',1,.39,3.50,3.63)
drum('Shell/Spot rim',16,.355,3.49,3.515,.334)
for i,r in enumerate([1.00,.897,.794]):
 z=i*.094
 drum('Pedestal/Tier '+str(i+1),2,r,z+.005,z+.103,0,80,.021)
 drum('Pedestal/Light channel '+str(i+1),15,r+.002,z+.051,z+.066,r-.005)
drum('Pedestal/Projection surface',1,.75,.281,.306)
drum('Pedestal/Cyan rim',16,.746,.305,.314,.731)
drum('Pedestal/Inner rim',0,.69,.305,.308,.685)
def box(c,x,y,z,w,h,d,b=.005,rot=0):
 bm=bmesh.new()
 bmesh.ops.create_cube(bm,size=1)
 for v in bm.verts:
  v.co.x*=w;v.co.y*=d;v.co.z*=h
 if b:
  bmesh.ops.bevel(bm,geom=list(bm.edges),offset=min(b,w*.22,h*.22,d*.22),segments=1,affect='EDGES')
 mat=Matrix.Rotation(rot,3,'Y')
 for v in bm.verts:
  a,e,f=mat@v.co+Vector((x,y,z))
  v.co=(side*2.52+a*cos(angle)-e*sin(angle),1.81+a*sin(angle)+e*cos(angle),f)
 m=bpy.data.meshes.new('T15 detail')
 bm.to_mesh(m);bm.free();emit(m,c)
for side,folder in [(-1,'Left gallery/'),(1,'Right gallery/')]:
 angle=-side*.76
 for iz,z in enumerate([1.01,2.18]):
  start(folder+['Display ledge','Upper ledge'][iz])
  for i in range(-5,6):
   x=i*.213
   y=-x*x*.151
   box(12,x,y,z,.218,.068,.51,.004)
   box(15,x,y-.249,z-.036,.22,.015,.022,.001)
   box(1,x,y+.015,z-.062,.217,.045,.36)
  for s in [-1,1]:
   box(11,s*.72,.085,z-.132,.056,.205,.28)
 # Books with contrasting jackets, embossed bands and page blocks.
 start(folder+'Reference books')
 for j in range(6):
  x=side*(.41+.096*j);h=[.38,.29,.45,.39,.33,.41][j]
  z=2.216 if side<0 else 1.046
  y=-x*x*.15-.035
  c=[10,1,7,5,0,4][j]
  box(c,x,y,z+h/2,.087,h,.234)
  box(13,x,y+.014,z+h-.012,.067,.018,.188)
  for dy in [.045,h-.057]:
   box(12,x,y-.118,z+dy,.077,.011,.007,.001)
 for ix,x in enumerate(([-.68,-.31] if side<0 else [.35,.73])):
  start(folder+'Cactus '+str(ix+1))
  y=-.12; z=1.045 if side<0 else 2.215
  u=1 if ix==0 else .7
  def pot(c,a,b,e,w,h,d): box(c,x+a*u,y+b*u,z+e*u,w*u,h*u,d*u)
  pot(23,0,0,.097,.225,.194,.217);pot(24,0,0,.18,.253,.05,.244)
  pot(3,0,0,.207,.205,.014,.196)
  pot(8,0,0,.427,.121,.442,.119)
  pot(7,-.034,-.061,.44,.017,.372,.006)
  for s in [-1,1]:
   v=.35+s*.054
   pot(8,s*.099,0,v,.14,.08,.096);pot(8,s*.154,0,v+.061,.078,.18,.083)
  pot(4,0,0,.672,.089,.057,.086)
 # Cascading angular vines beneath the shelf
 start(folder+'Hanging garden')
 for i in range(8):
  x=(i-3.5)*.136; count=[3,6,4,8,3,5,7,3][i]
  for j in range(count):
   y=-.18-.08*x*x;z=.94-j*.079
   xx=x+.029*sin(j*1.6+i)
   box(9,xx,y,z,.021,.111,.025,0)
   s=(-1)**(i+j)
   box([8,9,7,8,9][(i+j)%5],xx+s*.041,y-.02,z,.081,.052,.045,.004,s*.48)
   if (i+j*3)%11==0:box(4,xx,y-.04,z-.025,.044,.045,.04)
 if side<0:
  for seated,x,c in [(True,.092,19),(False,.616,20)]:
   start(folder+('Rose seated robot' if seated else 'Slate standing robot'))
   z=2.219; y=-.206 if seated else -.104
   def bot(col,a,b,e,w,h,d):box(col,x+a,y+b,z+e,w,h,d,.012)
   h=.126 if seated else .346
   bot(c,0,0,h,.308,.213,.206);bot(22,0,-.116,h,.133,.105,.034)
   bot(3,0,0,h+.135,.114,.068,.125)
   bot(c,0,0,h+.31,.357,.284,.256)
   bot(3,0,0,h+.491,.057,.085,.063);bot(22,0,0,h+.547,.106,.045,.098)
   for s in [-1,1]:
    bot(21,s*.077,-.137,h+.326,.072,.111,.029)
    bot(3,s*.184,0,h+.305,.028,.098,.092)
    bot(c,s*.206,0,h+.051,.089,.099,.144)
    bot(c,s*.211,-.041 if seated else 0,h-.065,.094,.116,.143)
    bot(3,s*.21,-.073 if seated else 0,h-.136,.068,.035,.092)
    if seated:
     bot(c,s*.077,-.144,.049,.107,.095,.253);bot(3,s*.077,-.282,.042,.08,.069,.042)
    else:
     bot(c,s*.076,0,.183,.105,.112,.13);bot(3,s*.076,0,.117,.075,.039,.095)
     bot(c,s*.076,-.023,.058,.103,.105,.158)
  start(folder+'Pixel landscape')
  box(3,.456,-.09,1.396,.875,.701,.094)
  box(1,.456,-.146,1.396,.812,.638,.03)
  box(0,.456,-.167,1.396,.747,.57,.018)
  for j,row in enumerate(['..........YYY','..WW.......YY','.WWWW.......Y','.............','...LL........','..LLGG.......','.LLGGGG......','..GGDG....P..','...BB..P..G..','LLLLLLLLLLLLL','GGGGGGGGGGGGG']):
   for i,p in enumerate(row):
    if p!='.':box(dict(W=13,Y=10,L=7,G=8,D=9,B=23,P=4)[p],.115+i*.0565,-.19,1.649-j*.051,.057,.052,.03,.0008)
 else:
  start(folder+'Yellow duck')
  box(10,-.294,-.093,2.354,.512,.271,.303,.024)
  box(10,-.418,-.12,2.62,.294,.259,.283,.017)
  box(10,-.025,-.104,2.462,.1,.152,.172)
  box(3,-.48,-.265,2.65,.048,.052,.022)
  box(22,-.577,-.162,2.561,.143,.062,.254)
  box(22,-.209,-.254,2.357,.20,.125,.027)
  start(folder+'Pixel sign')
  # Voxel letterforms recessed into a thick dark sign
  box(3,-.413,-.062,1.526,.876,.957,.119,.021)
  font={'P':'75644','I':'72227','X':'55255','E':'74647','L':'44447','A':'25755','T':'72222','H':'55755','3':'71217','D':'65556'}
  for j,word in enumerate(['PIXEL','PATH','3D']):
   for i,ch in enumerate(word):
    for k,line in enumerate(font[ch]):
     for col in range(3):
      if int(line)&(4>>col):
       box(13,-.415+(i*4+col-len(word)*2+1)*.04,-.146,1.896-j*.299-k*.046,.04,.046,.039,.001)
  for j in range(5):
   for i in range(2):
    box(4 if i==0 else 7,-.871+.077*(j%2),-.153,1.9-.062*j-i*.44,.063,.064,.082,.002)
with open(root+'Assets/Path/Art/Walkin.pproom','wb') as f:
 for name,data in draw.items():
  f.write(name.encode('ascii')+b'\0'+struct.pack('<i',len(data)))
  for c,v in data:
   f.write(struct.pack('<B9f',c,*sum(v,())))
print(len(draw),sum(map(len,draw.values())))

