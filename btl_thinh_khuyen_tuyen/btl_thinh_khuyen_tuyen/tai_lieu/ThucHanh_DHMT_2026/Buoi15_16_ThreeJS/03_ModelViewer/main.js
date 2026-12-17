// Học phần Đồ họa máy tính (HUCE) – Lab 15.3: nạp glTF và click chọn đối tượng
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';

const host = document.getElementById('view');
const scene = new THREE.Scene();
scene.background = new THREE.Color(0xeef1f5);
const camera = new THREE.PerspectiveCamera(45, host.clientWidth / host.clientHeight, 0.1, 2000);
const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setPixelRatio(window.devicePixelRatio);
renderer.setSize(host.clientWidth, host.clientHeight);
host.appendChild(renderer.domElement);
const canvas = renderer.domElement;

scene.add(new THREE.AmbientLight(0xffffff, 0.9));
const sun = new THREE.DirectionalLight(0xffffff, 2.2); sun.position.set(6, 12, 8); scene.add(sun);
const fill = new THREE.DirectionalLight(0xffffff, 0.8); fill.position.set(-8, 4, -6); scene.add(fill);
scene.add(new THREE.GridHelper(40, 40, 0x90a4ae, 0xdde3ea));

const controls = new OrbitControls(camera, canvas);
const loader = new GLTFLoader();
let root = null, selected = null;

/** Đưa mô hình vào scene, đặt camera nhìn toàn bộ (zoom extents – Buổi 14). */
function show(gltf) {
    if (root) scene.remove(root);
    root = gltf.scene; scene.add(root); select(null);
    const box = new THREE.Box3().setFromObject(root), sphere = box.getBoundingSphere(new THREE.Sphere());
    const d = sphere.radius / Math.sin(THREE.MathUtils.degToRad(camera.fov / 2));        // d = R / sin(FOV/2)
    controls.target.copy(sphere.center);
    camera.position.copy(sphere.center).add(new THREE.Vector3(0.7, 0.5, 0.8).normalize().multiplyScalar(d));
    let meshes = 0, tris = 0; const lines = [];
    root.traverse(o => {
        if (o.isMesh) {
            meshes++; tris += (o.geometry.index ? o.geometry.index.count : o.geometry.attributes.position.count) / 3;
            o.material = o.material.clone();              // mỗi cấu kiện một vật liệu riêng để tô sáng độc lập
            lines.push('  '.repeat(depth(o)) + (o.name || '(không tên)'));
        }
    });
    document.getElementById('stats').textContent = `${meshes} lưới, ${tris} tam giác\nBán kính bao: ${sphere.radius.toFixed(2)} m`;
    document.getElementById('tree').textContent = lines.join('\n');
}
const depth = o => { let n = 0; while (o.parent && o.parent !== root) { o = o.parent; n++; } return n; };

/** Tô sáng đối tượng chọn bằng thành phần phát sáng (emissive) – như vật liệu highlight của Buổi 11. */
function select(obj) {
    if (selected) selected.material.emissive.setHex(0x000000);
    selected = obj;
    const info = document.getElementById('info');
    if (!obj) { info.textContent = '(chưa chọn)'; return; }
    obj.material.emissive.setHex(0x664400);
    const box = new THREE.Box3().setFromObject(obj), s = box.getSize(new THREE.Vector3());
    const ex = obj.userData || {};                        // "extras" trong tệp glTF → userData
    info.textContent = `Tên node: ${obj.name}\nLoại: ${ex.loai ?? '?'}\nThể tích: ${ex.theTich !== undefined ? Number(ex.theTich).toFixed(3) + ' m³' : '?'}\n` +
        `Hộp bao (x; y; z): ${s.x.toFixed(2)} × ${s.y.toFixed(2)} × ${s.z.toFixed(2)} m\n(hệ Y lên: y là chiều cao)`;
}

// Click chọn: hai dòng tính ndc chính là công thức x_n, y_n của Buổi 14
const ray = new THREE.Raycaster(), ndc = new THREE.Vector2();
let downX = 0, downY = 0;
canvas.addEventListener('pointerdown', e => { downX = e.clientX; downY = e.clientY; });
canvas.addEventListener('click', e => {
    if (Math.hypot(e.clientX - downX, e.clientY - downY) > 4 || !root) return;      // đang kéo để xoay: không chọn
    const r = canvas.getBoundingClientRect();
    ndc.x = 2 * (e.clientX - r.left) / r.width - 1;
    ndc.y = 1 - 2 * (e.clientY - r.top) / r.height;
    ray.setFromCamera(ndc, camera);                       // tia qua pixel
    const hits = ray.intersectObject(root, true);         // đã xếp theo khoảng cách tăng dần
    select(hits.length > 0 ? hits[0].object : null);      // gần nhất
});

// Nạp mô hình mẫu (bất đồng bộ) và tệp .glb do người dùng chọn
loader.loadAsync('../models/khung.gltf').then(show).catch(err => { document.getElementById('stats').textContent = 'Lỗi nạp mô hình: ' + err.message; });
document.getElementById('file').addEventListener('change', async e => {
    const f = e.target.files[0]; if (!f) return;
    loader.parse(await f.arrayBuffer(), '', show, err => alert('Không đọc được tệp: ' + err.message));
});

renderer.setAnimationLoop(() => { controls.update(); renderer.render(scene, camera); });
window.addEventListener('resize', () => {
    camera.aspect = host.clientWidth / host.clientHeight; camera.updateProjectionMatrix();
    renderer.setSize(host.clientWidth, host.clientHeight);
});
window.__viewer = { scene, camera, select, get root() { return root; }, get selected() { return selected; } };   // cho kiểm thử tự động
