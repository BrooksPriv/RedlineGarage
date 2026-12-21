"""Build animation reference GLBs after the Foundry parts pass."""
import bpy
from math import radians
from mathutils import Matrix,Vector
from pathlib import Path
import json,struct

out=Path(__file__).resolve().parent
scene=bpy.context.scene
scene.render.fps=24
library={o.name:o for o in scene.objects}
def duplicate(name,loc=None):
    src=library[name]
    obj=src.copy()
    obj.data=src.data.copy()
    scene.collection.objects.link(obj)
    if loc is not None:obj.location=loc
    obj.select_set(True)
    return obj

def export(file):
    path=out/(file+'.glb')
    bpy.ops.export_scene.gltf(filepath=str(path),export_format='GLB',use_selection=True,
        export_yup=True,export_vertex_color='ACTIVE',export_animation_mode='ACTIONS',export_force_sampling=True,
        export_frame_range=False,export_skins=True)
    with path.open('rb') as stream:
        assert stream.read(4)==b'glTF'
        stream.seek(12)
        n,kind=struct.unpack('<II',stream.read(8))
        data=json.loads(stream.read(n))
    assert data['animations'] and all(a['channels'] for a in data['animations'])
    return data

# One reusable skeleton. Rigid weighting retains the hard joints in the miniature style.
bpy.ops.object.select_all(action='DESELECT')
arm=bpy.data.armatures.new('Dock17')
rig=bpy.data.objects.new('Technician',arm)
scene.collection.objects.link(rig)
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bones={
    'Hips':((0,0,.712),(0,0,1.216),None),
    'Head':((0,0,1.216),(0,0,1.79),'Hips')
}
for suffix,side in (('L',-1),('R',1)):
    bones['Arm.'+suffix]=((side*.35,0,1.15),(side*.35,0,.606),'Hips')
    bones['Leg.'+suffix]=((side*.15,0,.665),(side*.15,0,.056),'Hips')
bpy.ops.object.mode_set(mode='EDIT')
for name,(a,b,parent) in bones.items():
    bone=arm.edit_bones.new(name)
    bone.head=a
    bone.tail=b
    if parent:bone.parent=arm.edit_bones[parent]
bpy.ops.object.mode_set(mode='OBJECT')
for name,(a,b,parent) in bones.items():
    mesh=duplicate('Torso' if name=='Hips' else name.split('.')[0],a)
    mesh.data.transform(Matrix.Translation(mesh.location))
    mesh.location=(0,0,0)
    mesh.parent=rig
    weights=mesh.vertex_groups.new(name=name)
    weights.add(list(range(len(mesh.data.vertices))),1.0,'REPLACE')
    mesh.modifiers.new('Shared skeleton','ARMATURE').object=rig
    assert all(len(v.groups)==1 for v in mesh.data.vertices)
rig.animation_data_create()
for clip in ('Walk','Carry','Wrench','Weld','Inspect','Celebrate'):
    action=bpy.data.actions.new(clip)
    action.use_fake_user=True
    rig.animation_data.action=action
    for frame,wave in ((1,1),(7,0),(13,-1),(19,0),(25,1)):
        for bone in rig.pose.bones:
            side=-1 if bone.name.endswith('.L') else 1
            angle=0
            if bone.name.startswith('Leg') and clip in ('Walk','Carry'):angle=32*wave*side
            if bone.name.startswith('Arm'):
                angle={'Walk':-29*wave*side,'Carry':78,'Wrench':66+21*wave*side,
                       'Weld':72+6*wave,'Inspect':28,'Celebrate':132+20*wave}[clip]
            if bone.name=='Head':angle=-16 if clip in ('Wrench','Weld','Inspect') else 4*wave
            if bone.name=='Hips':
                angle=-17 if clip in ('Wrench','Weld','Inspect') else 0
                bone.location=(0,.054*abs(wave) if clip in ('Walk','Carry') else 0,0)
                bone.keyframe_insert('location',frame=frame)
            bone.rotation_mode='XYZ'
            bone.rotation_euler.x=radians(angle)
            bone.keyframe_insert('rotation_euler',frame=frame)
worker=export('Technician')
assert len(worker['skins'][0]['joints'])==6
assert len(worker['animations'])>=6
print('Worker clips:',[a['name'] for a in worker['animations']])

# Car clip combines steering pivots, suspension, wheels, hinged panels and hoist travel.
bpy.ops.object.select_all(action='DESELECT')
def pivot(name,loc):
    obj=bpy.data.objects.new(name,None)
    scene.collection.objects.link(obj)
    obj.location=loc
    obj.select_set(True)
    return obj
def keys(obj,attribute,index,values):
    for frame,value in values:
        getattr(obj,attribute)[index]=value if attribute=='location' else radians(value)
        obj.keyframe_insert(attribute,frame=frame,index=index)
lift=pivot('Lift',(0,0,0))
body=pivot('Suspension',(0,0,0))
body.parent=lift
for name in ('Shell2_0','Hood','Trunk','Door-1','Door1','Engine1','Turbo','Bumper'):
    part=duplicate(name)
    part.parent=body
    if name in ('Hood','Trunk','Door-1','Door1'):
        angle={'Hood':68,'Trunk':-64,'Door-1':-68,'Door1':68}[name]
        keys(part,'rotation_euler',2 if name.startswith('Door') else 0,
             [(1,0),(25,0),(45,angle),(104,angle),(119,0)])
    if name in ('Engine1','Turbo'):
        z=part.location.z
        keys(part,'location',2,[(1,z),(54,z),(72,z+1.65),(90,z),(119,z)])
for a in (-1,1):
    for k in (-1,1):
        hub=pivot(('Front' if k>0 else 'Rear')+('Left' if a<0 else 'Right'),(.922*a,1.32*k,.392))
        hub.parent=lift
        wheel=duplicate('Wheel',(0,0,0))
        wheel.parent=hub
        brake=duplicate('Brake',(0,0,0))
        brake.parent=hub
        keys(wheel,'rotation_euler',0,[(1,0),(9,-140),(17,-280),(25,-420)])
        if k>0:keys(hub,'rotation_euler',2,[(1,16),(25,0)])
        if k>0 and a==-1:keys(wheel,'location',0,[(1,0),(51,0),(67,-1.24),(84,-1.24),(94,0)])
keys(lift,'location',2,[(1,0),(25,0),(48,.89),(96,.89),(119,0)])
keys(body,'location',2,[(1,0),(12,-.055),(19,.039),(25,0)])
scene.frame_end=119
scene.frame_set(1)
# Hoist, lift and rails are rig fixtures. The production game builds these in Unity.
def fixture(name,pos,size,material,parent=None):
    import bmesh
    mesh=bpy.data.meshes.new(name)
    b=bmesh.new()
    bmesh.ops.create_cube(b,size=1)
    b.transform(Matrix.Diagonal(Vector((*size,1))))
    bmesh.ops.bevel(b,geom=list(b.edges),offset=min(.024,min(size)*.2),segments=1,affect='EDGES')
    assert all(edge.is_manifold for edge in b.edges)
    b.to_mesh(mesh)
    b.free()
    assert not mesh.validate()
    mesh.materials.append(library['Hood'].data.materials[material])
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    obj.parent=parent
    obj.location=pos
    obj.select_set(True)
    return obj
for side in (-1,1):
    fixture('Post',(1.65*side,0,1.53),(.31,.29,3.06),11)
    fixture('Cap',(1.65*side,0,3.1),(.35,.33,.12),5)
    fixture('Carriage',(1.52*side,0,.25),(.18,.38,.46),7,lift)
    obj=fixture('Fork',(1.04*side,0,.175),(1.07,.33,.121),5,lift)
    keys(obj,'rotation_euler',2,[(1,90),(25,0),(96,0),(119,90)])
fixture('Gantry',(2.01,1.37,2.04),(.23,.22,4.08),8)
fixture('Beam',(1,1.37,4.03),(2.36,.22,.22),8)
hook=pivot('Winch',(0,1.37,3.95))
fixture('Cable',(0,0,-.5),(.04,.04,1),1,hook)
for f,length in ((1,.25),(41,.25),(54,2.19),(72,.54),(90,2.19),(99,.25)):
    hook.scale.z=length
    hook.keyframe_insert('scale',index=2,frame=f)
path=out/'Service.glb'
bpy.ops.export_scene.gltf(filepath=str(path),export_format='GLB',use_selection=True,
    export_yup=True,export_vertex_color='ACTIVE',export_animation_mode='SCENE',export_anim_scene_split_object=False,export_force_sampling=True)
with path.open('rb') as stream:
    stream.seek(12)
    length,kind=struct.unpack('<II',stream.read(8))
    check=json.loads(stream.read(length))
assert len(check['animations'])==1
assert len(check['animations'][0]['channels'])>=18
assert all('COLOR_0' in mesh['primitives'][0]['attributes'] for mesh in worker['meshes'])
