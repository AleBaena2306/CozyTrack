"""Renderiza los 4 coches de la parrilla con fondo transparente para el icono y la ficha.
Uso: pip install bpy; python render_cars.py"""
import sys, os
sys.path.insert(0, "/home/claude/cozytrack/Tools/Blender")
import bpy
from common import *
import gen_cars as C
for name,fn in C.BUILDERS.items():
    reset_scene(); fn()
    cam = setup_preview((2.0, -2.5, 1.45), (0, 0.0, 0.18), res=(1000, 1000), samples=48)
    cam.data.lens = 55
    bpy.context.scene.render.film_transparent = True
    bpy.data.objects["PreviewFloor"].hide_render = True
    bpy.context.scene.cycles.use_denoising = True
    render(os.path.join(os.path.dirname(os.path.abspath(__file__)), "renders", f"car_{name}.png"))
