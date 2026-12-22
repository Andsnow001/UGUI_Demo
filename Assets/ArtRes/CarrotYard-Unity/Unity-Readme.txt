胡萝卜小院  /  CARROT YARD     ·     Unity 3D 静态模型包
=====================================================
14 个 OBJ 模型，共用 Farm.mtl 与 FarmPalette.png。无插件、无运行脚本、无预制体。
单位按 Unity 世界单位设计，Y 向上。模型单独使用，默认缩放均为 (1, 1, 1)。
CarrotYard.png 是用实际导出模型制作的摆放示意，灯光、阴影不在贴图里。

01  导入
将整份 CarrotYard 文件夹复制到工程的 Assets/ArtRes/ 下。务必让 OBJ、MTL 和 PNG 保持同目录。
进入 GameScene，把 Soil.obj 拖入 Hierarchy。确认地块宽 2 单位，土面棕色。
如导入后呈灰白色，在 Project 新建 Material，命名 Farm。当前项目用内置渲染管线，
Shader 选 Standard，Albedo 颜色白，旁边的贴图槽拖入 FarmPalette.png，Metallic 与 Smoothness 为 0。
把材质拖到模型的 Mesh Renderer / Materials / Element 0。所有模型复用这一个材质即可。
如果颜色互相渗透，选中 FarmPalette.png，Texture Type 设 Default、sRGB 开启、
Filter Mode 选 Point、Compression 选 None、Generate Mip Maps 关闭，再点 Apply。
如尺寸不符，检查 Model 导入的 Scale Factor。角色和木牌正面朝向以实际导入结果为准，
若看到背面，绕 Y 轴旋转外观 180°。不要点击 Generate Colliders 自动给所有模型加碰撞。
本包已校验 OBJ 文件与独立渲染，未在 Unity 编辑器内完成导入测试。

02  先做一块地
在 Hierarchy 创建空物体 FarmLand，Position 和 Rotation 归零，Scale 为 1。
将下列模型拖到它下面，设置局部坐标。不要额外套用占位 Cube 的缩放。

子物体            Local Position      开局       说明
Soil              (0, 0, 0)          显示       2 × 2 的地块。中间土垄顶面 Y = 0.161
Seedling          (0, 0.162, 0)      隐藏       幼苗
MatureCrop        (0, 0.162, 0)      隐藏       成熟胡萝卜
Highlight         (0, 0.177, 0)      隐藏       选中角标，与作物阶段无关

在编辑模式手动切换子物体左上角的复选框，看过三种状态后恢复开局状态。
把整个 FarmLand 从 Hierarchy 拖到 Assets/Prefabs/Farm/ 做成普通预制体。
保留当前实例，复制 8 个，分别摆在 X = -2.5 / 0 / 2.5 与 Z = 2.5 / 0 / -2.5 的交点，Y 都为 0。
用地块中心的 XZ 距离选中时，不需要给地块加碰撞。

03  地面、镜头、人物
GrassBase 位置 (0, 0, 0)，面积 30 × 24，顶面在 Y = 0。
已有 Plane 时只用一种地面，以免表面闪烁。若选 GrassBase，手动加 BoxCollider，
Center = (0, -0.16, 0)，Size = (30, 0.32, 24)，不要勾 Is Trigger。
Main Camera 切 Orthographic，位置 (0, 12, -8.4)，旋转 (55, 0, 0)，Size = 7。
预览图为 16∶10 近景，复现近景可调 Size = 5.25。保留一盏 Directional Light。

Farmer 是静态草帽农夫，原点在脚底，约 2 米高，没有绑定骨骼或动画。
建议用空物体 Player 作根，放在 (0, 0, -5)，缩放 1。挂 Rigidbody 和 CapsuleCollider，
胶囊 Center = (0, 1, 0)，Height = 2，Radius = 0.35。将 Farmer 作为子物体，局部位置归零。
若沿用中心位于 (0, 1, -5) 的占位 Capsule，先把根缩放恢复为 1，关掉它的 Mesh Renderer，
保留碰撞体，Farmer 作为子物体放到局部 (0, -1, 0)。两种方式二选一。

04  周边装饰
Oak / Pine           阔叶树与松树，沿左右边缘错落摆放，旋转 Y 并改变等比缩放。
Fence                横向木栅栏，中心间隔 2.5，在 Z = 4.62 排一行。侧边旋转 Y = 90°。
Boulders             岩石组，放在树下。
GrassTuft / Daisies  草丛和雏菊，交错点缀，保留农田周围的步行区。
SeedCrate            种子箱，参考位置 (-4.78, 0, -0.08)。
CarrotSign           胡萝卜木牌，参考位置 (-4.74, 0, 1.21)。
装饰仅用于摆放，买种子仍通过 UGUI 按钮完成。保存 GameScene 即可。

