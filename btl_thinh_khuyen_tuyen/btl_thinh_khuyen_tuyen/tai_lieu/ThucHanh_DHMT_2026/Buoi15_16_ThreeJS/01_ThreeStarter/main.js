// Học phần Đồ họa máy tính (HUCE) – Lab 15.1: ThreeStarter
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

// 3. Hình học: cùng dữ liệu với MeshGeometry3D của Lab 09 -----------------------
// Hình vuông 2 × 2 nằm trong mặt phẳng XY, pháp tuyến +Z. Mỗi đỉnh: 3 số vị trí, 3 số pháp tuyến, 2 số uv.
const g = new THREE.BufferGeometry();
g.setAttribute('position', new THREE.BufferAttribute(new Float32Array([0, 0, 0,   2, 0, 0,   2, 2, 0,   0, 2, 0]), 3));
g.setAttribute('normal',   new THREE.BufferAttribute(new Float32Array([0, 0, 1,   0, 0, 1,   0, 0, 1,   0, 0, 1]), 3));
g.setAttribute('uv',       new THREE.BufferAttribute(new Float32Array([0, 0,   1, 0,   1, 1,   0, 1]), 2));
g.setIndex([0, 1, 2,   0, 2, 3]);             // ngược chiều kim đồng hồ = mặt trước

// TODO (bài làm): thay hình vuông bằng hộp 24 đỉnh kích thước 2 × 1 × 3 (x × z × y), 6 mặt × 4 đỉnh,
//                 mỗi mặt một pháp tuyến (cạnh cứng). Gợi ý: viết hàm addQuad(a, b, c, d, n) như FlatQuad của Lab 09.

const material = new THREE.MeshPhongMaterial({ color: 0xcc9966, specular: 0x808080, shininess: 16, side: THREE.DoubleSide });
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
