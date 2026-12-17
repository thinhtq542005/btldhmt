// Học phần Đồ họa máy tính (HUCE) – Lab 15.2: tự viết shader Blinn-Phong
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';

// ---------------------------------------------------------------- VERTEX SHADER
// position, normal, modelViewMatrix, projectionMatrix, normalMatrix: Three.js cấp sẵn cho ShaderMaterial
const vertSrc = /* glsl */`
varying vec3 vN;      // pháp tuyến, không gian view
varying vec3 vPos;    // vị trí,     không gian view

void main() {
    vN = normalMatrix * normal;                           // (M⁻¹)ᵀ – Buổi 9
    vec4 mv = modelViewMatrix * vec4(position, 1.0);
    vPos = mv.xyz;
    gl_Position = projectionMatrix * mv;                  // P · V · M · p
}`;

// ---------------------------------------------------------------- FRAGMENT SHADER
const fragSrc = /* glsl */`
uniform vec3 uLight;      // hướng TỚI đèn, không gian view
uniform vec3 uKd, uKs;    // màu khuếch tán, màu gương
uniform float uAmb, uShin, uInt;
uniform int uMode;        // 1..5: các bước viết shader
varying vec3 vN, vPos;

void main() {
    vec3 n = normalize(vN);                               // nội suy làm vector ngắn lại → chuẩn hóa lại
    vec3 l = normalize(uLight);
    vec3 v = normalize(-vPos);                            // mắt ở gốc tọa độ của không gian view
    vec3 h = normalize(l + v);
    float diff = max(dot(n, l), 0.0);
    float spec = pow(max(dot(n, h), 0.0), uShin);                         // Blinn-Phong
    if (uMode == 5) spec = pow(max(dot(reflect(-l, n), v), 0.0), uShin);  // Phong: r = 2(n·l)n − l
    if (diff <= 0.0) spec = 0.0;

    vec3 c;
    if (uMode == 1)      c = vec3(0.85, 0.15, 0.15);
    else if (uMode == 2) c = n * 0.5 + 0.5;
    else if (uMode == 3) c = uAmb * uKd + uInt * diff * uKd;
    else                 c = uAmb * uKd + uInt * (diff * uKd + spec * uKs);
    gl_FragColor = vec4(c, 1.0);
}`;

// ---------------------------------------------------------------- cảnh
// Tắt quản lý màu để THREE.Color giữ nguyên giá trị nhập (so trực tiếp với bài tính tay)
THREE.ColorManagement.enabled = false;
const host = document.getElementById('view');
const scene = new THREE.Scene();
scene.background = new THREE.Color(0x20242b);
const camera = new THREE.PerspectiveCamera(40, host.clientWidth / host.clientHeight, 0.1, 100);
camera.position.set(0, 2.2, 6);
const renderer = new THREE.WebGLRenderer({ antialias: true, preserveDrawingBuffer: true });
renderer.setSize(host.clientWidth, host.clientHeight);
host.appendChild(renderer.domElement);

const mat = new THREE.ShaderMaterial({
    uniforms: {
        uLight: { value: new THREE.Vector3(0, 1, 0) },
        uKd: { value: new THREE.Color(0.8, 0.6, 0.4) },
        uKs: { value: new THREE.Color(0.5, 0.5, 0.5) },
        uAmb: { value: 0.2 }, uShin: { value: 16 }, uInt: { value: 0.5 }, uMode: { value: 4 }
    },
    vertexShader: vertSrc,
    fragmentShader: fragSrc
});
const sphere = new THREE.Mesh(new THREE.SphereGeometry(1, 64, 32), mat);
sphere.position.set(0, 1, 0);
const floor = new THREE.Mesh(new THREE.PlaneGeometry(8, 8), mat);
floor.rotation.x = -Math.PI / 2;              // mặt phẳng XZ, pháp tuyến +Y
scene.add(sphere, floor);

const controls = new OrbitControls(camera, renderer.domElement);
controls.target.set(0, 0.8, 0);

// Dấu pixel được đo (giữa màn hình)
const mark = document.createElement('div');
mark.style.cssText = 'position:absolute;left:50%;top:50%;width:9px;height:9px;margin:-6px 0 0 -6px;border:1.5px solid #fff;outline:1px solid #000;pointer-events:none';
host.appendChild(mark);

// ---------------------------------------------------------------- giao diện → uniform
const $ = id => document.getElementById(id);
const lightWorld = new THREE.Vector3();
function readUi() {
    for (const el of document.querySelectorAll('#panel input[type=range]')) el.nextElementSibling.textContent = Number(el.value).toFixed(2);
    mat.uniforms.uKd.value.setRGB(+$('kdr').value, +$('kdg').value, +$('kdb').value);
    mat.uniforms.uKs.value.setRGB(+$('ks').value, +$('ks').value, +$('ks').value);
    mat.uniforms.uShin.value = +$('shin').value;
    mat.uniforms.uAmb.value = +$('amb').value;
    mat.uniforms.uInt.value = +$('inten').value;
    mat.uniforms.uMode.value = +$('mode').value;
    const a = THREE.MathUtils.degToRad(+$('lang').value);          // góc giữa hướng tới đèn và phương thẳng đứng
    lightWorld.set(0, Math.cos(a), Math.sin(a));                    // hệ Y lên: (0; cos; sin)
}
document.getElementById('panel').addEventListener('input', readUi);
readUi();

// Ví dụ Buổi 10: P (0;0;0) trên sàn, n hướng lên; l = (0; −0,6; 0,8) hệ Z lên → (0; 0,8; 0,6) hệ Y lên;
// mắt ngay phía trên P; f_att = 0,5 đưa vào "Cường độ đèn". Kết quả mong đợi: RGB (150; 119; 89).
$('b10').addEventListener('click', () => {
    $('kdr').value = 0.8; $('kdg').value = 0.6; $('kdb').value = 0.4; $('ks').value = 0.5; $('shin').value = 16;
    $('amb').value = 0.2; $('inten').value = 0.5; $('lang').value = 36.87; $('mode').value = 4;
    sphere.visible = false;
    camera.position.set(0, 5, 0.0001); controls.target.set(0, 0, 0); controls.update();
    readUi();
});

// ---------------------------------------------------------------- vòng lặp vẽ
const px = new Uint8Array(4);
renderer.setAnimationLoop(() => {
    controls.update();
    // uLight phải ở không gian view: nhân hướng (world) với ma trận View của camera
    camera.updateMatrixWorld();
    mat.uniforms.uLight.value.copy(lightWorld).transformDirection(camera.matrixWorldInverse);
    renderer.render(scene, camera);
    const gl = renderer.getContext();
    gl.readPixels(gl.drawingBufferWidth >> 1, gl.drawingBufferHeight >> 1, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, px);
    window.__pixel = [px[0], px[1], px[2]];
    $('info').textContent = `Pixel giữa màn hình: RGB (${px[0]}; ${px[1]}; ${px[2]})\n` +
        `l (view) = (${mat.uniforms.uLight.value.toArray().map(v => v.toFixed(3)).join('; ')})\n` +
        `Ví dụ Buổi 10: Blinn-Phong (150; 119; 89), Phong (124; 94; 63)`;
});

window.addEventListener('resize', () => {
    camera.aspect = host.clientWidth / host.clientHeight; camera.updateProjectionMatrix();
    renderer.setSize(host.clientWidth, host.clientHeight);
});
