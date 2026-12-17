// Học phần Đồ họa máy tính (HUCE) – Lab 15.1: ThreeStarter – ĐÁP ÁN (hộp 24 đỉnh)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';

const host = document.getElementById('view');

// 1. Scene – Camera – Renderer -------------------------------------------------
const scene = new THREE.Scene();
scene.background = new THREE.Color(0xeef1f5);

const camera = new THREE.PerspectiveCamera(50, host.clientWidth / host.clientHeight, 0.1, 1000);   // FOV DỌC (độ)
camera.position.set(6, 5, 8);                 // Three.js: trục Y hướng lên

const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setPixelRatio(window.devicePixelRatio);
renderer.setSize(host.clientWidth, host.clientHeight);
host.appendChild(renderer.domElement);        // <canvas>

// 2. Đèn ------------------------------------------------------------------------
scene.add(new THREE.AmbientLight(0xffffff, 0.4));
const sun = new THREE.DirectionalLight(0xffffff, 2.0);
sun.position.set(5, 10, 3);                   // tia đi từ position tới gốc tọa độ
scene.add(sun);

// 3. Hình học: hộp 24 đỉnh 2 × 1 × 3 (x × z × y) – ĐÁP ÁN ---------------------------
const pos = [], nor = [], uv = [], idx = [];
/** Tứ giác phẳng a, b, c, d (CCW nhìn từ ngoài), pháp tuyến n: 4 đỉnh riêng → cạnh cứng. */
function addQuad(a, b, c, d, n) {
    const i = pos.length / 3;
    for (const p of [a, b, c, d]) { pos.push(...p); nor.push(...n); }
    uv.push(0, 0,  1, 0,  1, 1,  0, 1);
    idx.push(i, i + 1, i + 2,   i, i + 2, i + 3);
}
const X = 2, Y = 3, Z = 1;
addQuad([0, 0, Z], [X, 0, Z], [X, Y, Z], [0, Y, Z], [0, 0, 1]);      // trước  (+Z)
addQuad([X, 0, 0], [0, 0, 0], [0, Y, 0], [X, Y, 0], [0, 0, -1]);     // sau    (−Z)
addQuad([X, 0, Z], [X, 0, 0], [X, Y, 0], [X, Y, Z], [1, 0, 0]);      // phải   (+X)
addQuad([0, 0, 0], [0, 0, Z], [0, Y, Z], [0, Y, 0], [-1, 0, 0]);     // trái   (−X)
addQuad([0, Y, Z], [X, Y, Z], [X, Y, 0], [0, Y, 0], [0, 1, 0]);      // trên   (+Y)
addQuad([0, 0, 0], [X, 0, 0], [X, 0, Z], [0, 0, Z], [0, -1, 0]);     // dưới   (−Y)

const g = new THREE.BufferGeometry();
g.setAttribute('position', new THREE.BufferAttribute(new Float32Array(pos), 3));
g.setAttribute('normal',   new THREE.BufferAttribute(new Float32Array(nor), 3));
g.setAttribute('uv',       new THREE.BufferAttribute(new Float32Array(uv), 2));
g.setIndex(idx);

const material = new THREE.MeshPhongMaterial({ color: 0xcc9966, specular: 0x808080, shininess: 16, side: THREE.FrontSide });   // FrontSide: mặt nào bị lật sẽ biến mất → dễ phát hiện lỗi chiều cuốn
const mesh = new THREE.Mesh(g, material);
scene.add(mesh);

// 4. Trợ giúp quan sát ------------------------------------------------------------
scene.add(new THREE.GridHelper(10, 10, 0x90a4ae, 0xcfd8dc));     // lưới trên mặt phẳng XZ (mặt đất của hệ Y lên)
scene.add(new THREE.AxesHelper(3));                              // X đỏ, Y lục, Z lam

// 5. Điều khiển camera, vòng lặp vẽ, đổi kích thước --------------------------------
const controls = new OrbitControls(camera, renderer.domElement);
controls.target.set(1, 1, 0);

renderer.setAnimationLoop(() => {
    controls.update();
    renderer.render(scene, camera);
});

window.addEventListener('resize', () => {
    camera.aspect = host.clientWidth / host.clientHeight;
    camera.updateProjectionMatrix();          // tính lại ma trận chiếu
    renderer.setSize(host.clientWidth, host.clientHeight);
});

document.getElementById('info').textContent =
    `Three.js r${THREE.REVISION}\nSố đỉnh: ${g.getAttribute('position').count}\nSố tam giác: ${g.getIndex().count / 3}`;
