"""blender -b --factory-startup --python-exit-code 1 -P Art/foundry.py"""
import bpy, bmesh, math, struct, pathlib
from mathutils import Matrix, Vector
from math import radians

root = pathlib.Path(__file__).resolve().parents[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.scene.unit_settings.system='METRIC'
# Model in metres, X right, Y forward, Z up. Slot zero is swappable paint.
colors='F25439 172238 334568 94D2DA F9EFD7 FFA938 121725 8799AC FB4331 31BCC3 B97850 25508A 77422D D1DAE1 463246 6AEEE1'.split()
mats=[]
for i,c in enumerate(colors):
    m=bpy.data.materials.new('Paint' if not i else 'Enamel_'+c)
    m.diffuse_color=tuple((int(c[j:j+2],16)/255)**2.2 for j in (0,2,4))+(1,)
    mats.append(m)
parts=[]
def begin(name,pivot=(0,0,0)):
    global bm,key,origin
    key,origin,bm=name,Vector(pivot),bmesh.new()
def piece(c,p,size,b=.025,axis=None,n=12,rot=(0,0,0)):
    tmp=bmesh.new()
    if axis is None: bmesh.ops.create_cube(tmp,size=1)
    else:
        bmesh.ops.create_cone(tmp,cap_ends=True,cap_tris=False,segments=n,radius1=.5,radius2=.5,depth=1)
        tmp.transform(Matrix.Rotation(radians(90),4,axis))
    tmp.transform(Matrix.Diagonal(Vector((*size,1))))
    if b:
        bmesh.ops.bevel(tmp,geom=list(tmp.edges),offset=min(b,min(size)*.27),segments=1,affect='EDGES')
    for a,angle in zip('XYZ',rot):
        if angle: tmp.transform(Matrix.Rotation(radians(angle),4,a))
    tmp.transform(Matrix.Translation(Vector(p)-origin))
    vs={v:bm.verts.new(v.co) for v in tmp.verts}
    for f in tmp.faces: bm.faces.new([vs[v] for v in f.verts]).material_index=c
    tmp.free()
def end(scaffold=False):
    assert scaffold or not any(not e.is_manifold for e in bm.edges),key
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.normal_update()
    mesh=bpy.data.meshes.new(key)
    bm.to_mesh(mesh);bm.free()
    for m in mats: mesh.materials.append(m)
    obj=bpy.data.objects.new(key,mesh)
    bpy.context.collection.objects.link(obj)
    obj.location=origin
    assert not mesh.validate() and len(mesh.polygons)>0 and len(mesh.polygons)<12000,key
    assert all(f.area>1e-8 for f in mesh.polygons),key
    assert all(math.isfinite(a) and abs(a)<6 for v in mesh.vertices for a in v.co),key
    parts.append(obj)

# Re-map the two CC0 scenery meshes to the shop palette using their atlas UVs.
for key,source,width in [('CityFlat','building_A_withoutBase',4.6),('Tower','watertower',3)]:
    bpy.ops.import_scene.gltf(filepath=str(root/'Art/CityBits'/(source+'.gltf')))
    obj=bpy.context.selected_objects[0]
    mesh=obj.data
    tex=next(i for i in bpy.data.images if i.name.startswith('citybits_texture'))
    pixels=tex.pixels[:]
    uv=mesh.uv_layers.active.data
    mesh.calc_loop_triangles()
    begin(key)
    origin3=Vector(((min(v.co[a] for v in mesh.vertices)+max(v.co[a] for v in mesh.vertices))/2 for a in range(3)))
    origin3.z=min(v.co.z for v in mesh.vertices)
    scale=min(width/max(obj.dimensions.x,obj.dimensions.y),5.8/obj.dimensions.z)
    for tri in mesh.loop_triangles:
        coords=[(mesh.vertices[k].co-origin3)*scale for k in tri.vertices]
        if tri.area*scale*scale<1e-7:continue
        face=bm.faces.new([bm.verts.new(co) for co in coords])
        u,v=[sum(uv[k].uv[a] for k in tri.loops)/3 for a in range(2)]
        idx=(int(u*tex.size[0])%tex.size[0]+int(v*tex.size[1])%tex.size[1]*tex.size[0])*4
        face.material_index=min(range(1,16),key=lambda i:sum((mats[i].diffuse_color[j]-pixels[idx+j])**2 for j in range(3)))
    bpy.data.objects.remove(obj,do_unlink=True)
    end(scaffold=True)

begin('Trolley')
piece(0,(0,0,.13),(.58,1,.19),.06)
for a in [-1,1]:
    for k in [-1,1]:piece(6,(a*.28,k*.35,.09),(.09,.18,.18),0,'Y')
piece(7,(0,-.62,.54),(.08,.08,.93),.01,rot=(18,0,0))
piece(6,(0,-.78,.95),(.37,.11,.1))
end()
begin('Bellows')
for k in range(4):piece(0 if k==3 else 6,(0,0,.09+.12*k),(.72,.72,.14),.035,'Z')
end()

for i in range(6):
    h=[.62,.54,.44,.49,.39,.42][i]
    back=[-1.62,-1.19,-1.02,-1.5,-1.08,-.9][i]
    for lod in range(2):
        begin('Shell%d_%d'%(i,lod))
        piece(1,(0,0,.34),(1.89,4.12,.27),.09)
        piece(0,(0,0,.58),(1.94,4.16,.36),.13)
        piece(2,(0,(back+.78)/2,.88+h*.43),(1.71,.78-back,h+.12),.18)
        piece(0,(0,(back+.74)/2-.08,.9+h),(1.62,.38-back,.105),.055)
        piece(3,(0,.687,.88+h*.5),(1.53,.082,h*.9),.035,rot=(24,0,0))
        for a in (-1,1):
            piece(0,(a*.835,0,.85),(.24,3.98,.22),.08)
            piece(0,(a*.85,-.65,1.02),(.085,.095,h+.15),.02)
            for k in (-1,1):
                piece(4 if k==1 else 8,(a*.651,k*2.065,.706),(.515,.09,.166),.04)
                if lod: piece(6,(a*.92,k*1.32,.375),(.37,.76,.76),0,'Y',10)
            if not lod:
                piece(1,(a*.943,.57,.973),(.28,.18,.117))
                piece(13,(a*.452,-2.05,.25),(.18,.36,.17),.02,'X')
                piece(1,(a*.974,0,.325),(.055,1.95,.12))
        piece(6,(0,2.08,.538),(1.16,.04,.265))
        piece(4,(0,-2.085,.56),(.56,.045,.2))
        if lod:
            piece(0,(0,1.34,.86),(1.64,1.34,.18))
            piece(0,(0,-1.52,.86),(1.6,1.05,.15))
        end()
begin('Hood',(0,.75,.93))
piece(0,(0,1.39,.899),(1.51,1.27,.108),.04)
for a in (-1,1): piece(1,(a*.53,1.14,.956),(.11,.34,.018))
end()
begin('Trunk',(0,-1.16,.92));piece(0,(0,-1.6,.88),(1.54,.91,.13));end()
for a in (-1,1):
    begin('Door'+str(a),(a*.955,.61,.82))
    piece(0,(a*.967,.005,.692),(.071,1.19,.492))
    piece(2,(a*.884,.005,1.122),(.055,1.14,.37))
    piece(13,(a*1.007,-.38,.848),(.03,.206,.05))
    end()
begin('Wheel')
piece(6,(0,0,0),(.378,.78,.78),.055,'Y',16)
for a in (-1,1):
    piece(7,(a*.189,0,0),(.031,.524,.524),.008,'Y')
    piece(1,(a*.207,0,0),(.03,.42,.42),0,'Y')
    for j in range(3):piece(13,(a*.227,0,0),(.028,.077,.459),0,rot=(j*60,0,0))
    piece(5,(a*.247,0,0),(.04,.139,.139),0,'Y')
end()
begin('Brake');piece(7,(0,0,0),(.135,.48,.48),.01,'Y');piece(8,(0,.18,0),(.176,.15,.28));end()
for i in range(2):
    begin('Engine'+str(i),(0,1.37,.81))
    piece(1,(0,1.37,.687),(.88,1,.364))
    for a in (-1,1):
        piece(8 if i else 7,(a*.262,1.37,.863),(.36,.81,.143))
        for j in range(4):piece(13,(a*.27,1.1+j*.17,.94),(.225,.06,.02),0)
    end()
begin('Turbo')
piece(7,(.566,1.58,.982),(.424,.4,.37),.03,'X')
piece(1,(.566,1.37,.982),(.234,.04,.21),0,'X')
piece(13,(.23,1.632,1.076),(.726,.134,.134),.01,'Y')
end()
begin('Wing')
piece(1,(0,-1.886,1.266),(2.11,.36,.103))
for a in (-1,1): piece(1,(a*.63,-1.886,1.092),(.07,.14,.35))
end()
begin('Bumper');piece(1,(0,2.047,.28),(1.99,.23,.12));end()
begin('Seat');piece(12,(0,0,0),(.51,.45,.66));end()
begin('Torso',(0,0,.712))
piece(0,(0,0,.951),(.574,.39,.596),.095)
piece(1,(0,0,.716),(.575,.415,.115))
piece(5,(0,.215,.735),(.14,.042,.102))
piece(4,(0,.194,1.036),(.527,.033,.082))
end()
begin('Head',(0,0,1.216))
piece(10,(0,0,1.495),(.589,.539,.569),.12)
piece(14,(0,-.154,1.589),(.61,.33,.42),.08)
for a in (-1,1):piece(6,(a*.135,.269,1.49),(.06,.036,.082))
piece(0,(0,0,1.756),(.66,.606,.219),.096)
piece(0,(0,.291,1.697),(.664,.354,.07))
piece(4,(0,.302,1.776),(.21,.023,.102))
end()
begin('Leg')
piece(2,(0,0,-.283),(.246,.3,.586),.056)
piece(6,(0,.063,-.561),(.265,.427,.18),.046)
end()
begin('Arm')
piece(0,(0,0,-.125),(.225,.28,.32),.045)
piece(10,(0,0,-.365),(.178,.215,.26),.035)
piece(1,(0,.04,-.51),(.208,.25,.2),.05)
end()
begin('Spanner');piece(13,(0,0,.13),(.074,.064,.485))
for a in (-1,1):piece(13,(a*.072,0,.37),(.075,.084,.169))
end()
begin('Parcel');piece(5,(0,0,0),(.58,.36,.416));piece(4,(0,0,.01),(.119,.385,.425));end()
for name,size in [('Car',(2,4.2,1.5)),('Actor',(.69,.6,1.8))]:
    begin('UCX_'+name);piece(1,(0,0,size[2]/2),size,0);end()
assert len(set(p.name for p in parts))==len(parts)
# Same triangulation for glTF and Unity. Flat normals and palette coordinates
# are reconstructed by the runtime reader. Unity is Y-up, left handed.
with open(root/'Assets/Resources/Foundry.bytes','wb') as out:
    def write(fmt,*args):out.write(struct.pack('<'+fmt,*args))
    def vec(v):write('fff',v.x,v.z,v.y)
    write('II',1,len(parts))
    for o in parts:
        m=o.data
        write('B',len(o.name));out.write(o.name.encode())
        vec(o.location)
        write('II',len(m.vertices),len(m.polygons))
        for v in m.vertices:vec(v.co)
        for f in m.polygons:write('HHHB',*reversed(f.vertices),f.material_index)
# Per-part ambient occlusion on glTF corners. Keep moving pieces independent.
from mathutils.bvhtree import BVHTree
def bake_occlusion(obj):
    mesh=obj.data
    tree=BVHTree.FromPolygons([v.co for v in mesh.vertices],
                              [f.vertices[:] for f in mesh.polygons],all_triangles=True)
    colors=mesh.color_attributes.new(name='Occlusion',type='FLOAT_COLOR',domain='CORNER')
    mesh.color_attributes.active_color=colors
    for face in mesh.polygons:
        n=face.normal
        tangent=n.orthogonal().normalized()
        bitangent=n.cross(tangent)
        rays=[n,(n*.68+tangent).normalized(),(n*.68-tangent).normalized(),
              (n*.68+bitangent).normalized(),(n*.68-bitangent).normalized()]
        for idx in face.loop_indices:
            v=mesh.vertices[mesh.loops[idx].vertex_index].co
            sample=v.lerp(face.center,.06)+n*.0015
            occ=0
            for ray in rays:
                hit=tree.ray_cast(sample,ray,.28)[3]
                if hit is not None:occ+=1-hit/.28
            shade=1-.074*occ
            colors.data[idx].color=(shade,shade,shade,1)
for obj in parts:
    if not obj.name.startswith('UCX_'):bake_occlusion(obj)
bpy.ops.export_scene.gltf(export_vertex_color='ACTIVE',filepath=str(root/'Art/Dock17.glb'),export_format='GLB',export_yup=True)
print('Validated',len(parts),'parts')

import runpy
runpy.run_path(str(root/'Art/rigs.py'))
