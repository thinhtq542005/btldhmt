// Học phần Đồ họa máy tính (HUCE) – Lab 16: demo Advanced Lighting và PBR (không yêu cầu cài đặt lại)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js';

const host = document.getElementById('view');
const scene = new THREE.Scene();
scene.background = new THREE.Color(0xdfe6ee);
const camera = new THREE.PerspectiveCamera(45, host.clientWidth / host.clientHeight, 0.1, 200);
camera.position.set(7, 5.5, 10);
const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setPixelRatio(window.devicePixelRatio);
renderer.setSize(host.clientWidth, host.clientHeight);
host.appendChild(renderer.domElement);
const controls = new OrbitControls(camera, renderer.domElement);
controls.target.set(0, 1.2, 0);

// Môi trường cho PBR: ảnh môi trường sinh sẵn (RoomEnvironment) → lọc trước bằng PMREM
const pmrem = new THREE.PMREMGenerator(renderer);
const envTex = pmrem.fromScene(new RoomEnvironment(), 0.04).texture;

// ---------------------------------------------------------------- texture thủ tục: gạch (màu) + normal map
function brickTextures(size = 512) {
    const rows = 8, cols = 4, m = 0.07;
    const height = new Float32Array(size * size), color = document.createElement('canvas'), normal = document.createElement('canvas');
    color.width = color.height = normal.width = normal.height = size;
    const cc = color.getContext('2d'), nc = normal.getContext('2d'), ci = cc.createImageData(size, size), ni = nc.createImageData(size, size);
    const hash = (a, b) => { const s = Math.sin(a * 127.1 + b * 311.7) * 43758.5453; return s - Math.floor(s); };
    for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) {
        const u = (x + 0.5) / size, v = (y + 0.5) / size, r = Math.floor(v * rows), xx = u * cols + 0.5 * (r % 2);
        const fx = xx - Math.floor(xx), fy = v * rows - r, mx = m * cols / rows * 0.5;
        const e = Math.min(Math.min(fx, 1 - fx) / mx, Math.min(fy, 1 - fy) / m), k = Math.min(Math.max(e * 3, 0), 1);
        height[y * size + x] = k;                                       // 1 trên viên gạch, 0 ở mạch vữa
        const tint = 0.82 + 0.3 * hash(Math.floor(xx) % cols, r), i = (y * size + x) * 4;
        ci.data[i] = 255 * (0.78 + (0.62 * tint - 0.78) * k); ci.data[i + 1] = 255 * (0.76 + (0.27 * tint - 0.76) * k);
        ci.data[i + 2] = 255 * (0.72 + (0.18 * tint - 0.72) * k); ci.data[i + 3] = 255;
    }
    for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) {    // pháp tuyến = đạo hàm của độ cao, mã hóa RGB = (n + 1)/2
        const hx = height[y * size + (x + 1) % size] - height[y * size + (x + size - 1) % size];
        const hy = height[((y + 1) % size) * size + x] - height[((y + size - 1) % size) * size + x];
        const n = new THREE.Vector3(-hx * 3, hy * 3, 1).normalize(), i = (y * size + x) * 4;
        ni.data[i] = 255 * (n.x * 0.5 + 0.5); ni.data[i + 1] = 255 * (n.y * 0.5 + 0.5); ni.data[i + 2] = 255 * (n.z * 0.5 + 0.5); ni.data[i + 3] = 255;
    }
    cc.putImageData(ci, 0, 0); nc.putImageData(ni, 0, 0);
    const ct = new THREE.CanvasTexture(color), nt = new THREE.CanvasTexture(normal);
    ct.colorSpace = THREE.SRGBColorSpace;                                // texture MÀU: giải mã gamma trước khi tính sáng
    for (const t of [ct, nt]) { t.wrapS = t.wrapT = THREE.RepeatWrapping; t.repeat.set(2, 1); t.anisotropy = 8; }
    return { ct, nt };                                                   // normal map là DỮ LIỆU: không giải mã gamma
}
const { ct, nt } = brickTextures();

// ---------------------------------------------------------------- cảnh
const floor = new THREE.Mesh(new THREE.PlaneGeometry(24, 24), new THREE.MeshStandardMaterial({ color: 0xb8bcc2, roughness: 0.9 }));
floor.rotation.x = -Math.PI / 2; floor.receiveShadow = true; scene.add(floor);

const wallMat = new THREE.MeshStandardMaterial({ map: ct, normalMap: nt, roughness: 0.85 });
const wall = new THREE.Mesh(new THREE.BoxGeometry(6, 3, 0.22), wallMat);
wall.position.set(0, 1.5, -2.5); wall.castShadow = wall.receiveShadow = true; scene.add(wall);

const column = new THREE.Mesh(new THREE.BoxGeometry(0.4, 3, 0.4), new THREE.MeshStandardMaterial({ color: 0x8d6e63, roughness: 0.8 }));
column.position.set(-2.6, 1.5, 0.6); column.castShadow = column.receiveShadow = true; scene.add(column);
const beam = new THREE.Mesh(new THREE.BoxGeometry(5.6, 0.4, 0.3), new THREE.MeshStandardMaterial({ color: 0xef8a3c, roughness: 0.7 }));
beam.position.set(0, 2.8, 0.6); beam.castShadow = true; scene.add(beam);
const column2 = column.clone(); column2.position.x = 2.6; scene.add(column2);

const balls = [];
[0.1, 0.3, 0.5, 0.7, 0.9].forEach((rough, i) => {
    const b = new THREE.Mesh(new THREE.SphereGeometry(0.42, 48, 24), new THREE.MeshStandardMaterial({ color: 0xbf3326, roughness: rough, metalness: 0 }));
    b.position.set(-2 + i, 0.42, 2.2); b.castShadow = b.receiveShadow = true; scene.add(b); balls.push(b);
});

const hemi = new THREE.HemisphereLight(0xffffff, 0x8a8f98, 0.35); scene.add(hemi);
const sun = new THREE.DirectionalLight(0xffffff, 3);
sun.position.set(5, 8, 6); sun.castShadow = true;
Object.assign(sun.shadow.camera, { left: -8, right: 8, top: 8, bottom: -8, near: 0.5, far: 30 });   // hộp chiếu trực giao của đèn (lượt vẽ 1)
scene.add(sun);

// ---------------------------------------------------------------- giao diện
const $ = id => document.getElementById(id);
function apply() {
    for (const el of document.querySelectorAll('#panel input[type=range]')) el.nextElementSibling.textContent = Number(el.value).toFixed(2);
    renderer.outputColorSpace = $('srgb').checked ? THREE.SRGBColorSpace : THREE.LinearSRGBColorSpace;     // gamma
    renderer.toneMapping = [THREE.NoToneMapping, THREE.ReinhardToneMapping, THREE.ACESFilmicToneMapping][$('tone').selectedIndex];   // HDR → [0; 1]
    renderer.toneMappingExposure = +$('expo').value;
    sun.intensity = +$('sunI').value;

    renderer.shadowMap.enabled = $('shadow').checked;                                                      // bóng đổ: lượt vẽ từ đèn
    renderer.shadowMap.type = $('pcf').value === 'pcf' ? THREE.PCFShadowMap : THREE.BasicShadowMap;
    const size = +$('smap').value;
    if (sun.shadow.mapSize.x !== size) { sun.shadow.mapSize.set(size, size); sun.shadow.map?.dispose(); sun.shadow.map = null; }
    sun.shadow.bias = +$('bias').value * 1e-3;

    wallMat.normalMap = $('nmap').checked ? nt : null;
    for (const b of balls) { b.material.metalness = $('metal').checked ? 1 : 0; b.material.color.setHex($('metal').checked ? 0xffc04d : 0xbf3326); }
    scene.environment = $('env').checked ? envTex : null;
    scene.traverse(o => { if (o.material) o.material.needsUpdate = true; });
    $('info').textContent = `Three.js r${THREE.REVISION}\nshadow.bias = ${sun.shadow.bias.toFixed(4)}\nshadow map ${size} × ${size}`;
}
$('panel').addEventListener('input', apply);
apply();

renderer.setAnimationLoop(() => { controls.update(); renderer.render(scene, camera); });
window.addEventListener('resize', () => {
    camera.aspect = host.clientWidth / host.clientHeight; camera.updateProjectionMatrix();
    renderer.setSize(host.clientWidth, host.clientHeight);
});
