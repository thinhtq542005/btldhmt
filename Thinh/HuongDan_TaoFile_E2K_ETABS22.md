# HƯỚNG DẪN CHUẨN TẠO FILE `.e2k` CHO ETABS v22.0.0 (DÙNG CHO AI)

**Phiên bản đối chiếu:** ETABS Ultimate **22.0.0**  
**Nguồn xác thực 100% (thực tế xuất từ ETABS 22.0.0 & đã import thành công):**
- `btl_thinh_khuyen_tuyen/Etabs/A23-NGHIA DO.$et`
- `btl_thinh_khuyen_tuyen/Etabs/C8-DN1 NGHIA DO.$et`
- 5 mô hình thực nghiệm `NhaBaTang_Luoi3x4.e2k` … `Nha40Tang_Luoi3x4.e2k` (đã import trực tiếp vào ETABS 22.0.0).

> **Mục đích file này:** Đính kèm file này cho AI mỗi khi cần sinh mô hình `.e2k` bằng Python/script để **import vào ETABS 22.0.0 chạy ngay lần đầu**, tránh hoàn toàn các lỗi cú pháp đời cũ (`ETABS v9 / 2013 / 2016`) mà AI thường tự đoán sai.

---

## 1. Quy tắc bắt buộc cấp file (Sai 1 điểm = lỗi `"May not be a valid ETABS 22.0.0 text file"`)

1. **Mã hóa (Encoding):** **ASCII thuần**, tuyệt đối **KHÔNG có UTF-8 BOM** (`\xef\xbb\xbf`) và **KHÔNG dùng tiếng Việt có dấu** trong tên tầng, tên vật liệu, tiết diện, tiêu đề, đường dẫn trong dòng comment đầu file.
2. **Xuống dòng (Line endings):** Bắt buộc **CRLF (`\r\n`)** chuẩn Windows.
3. **Dòng đầu tiên (Header):**
   ```text
   $ File C:\path\to\model.e2k saved 12/26/2026 10:30:00 PM
    
   ```
   *(Dòng 1 có định dạng `$ File <đường dẫn> saved <ngày giờ>`, dòng 2 là một dòng trống/khoảng trắng.)*
4. **Dòng kết thúc bắt buộc (QUAN TRỌNG NHẤT):**
   File **bắt buộc** phải có lệnh `  END` ngay trước `$ END OF MODEL FILE` và kết thúc bằng `\r\n`:
   ```text
   $ LOG
     STARTCOMMENTS  
   ETABS Ultimate  22.0.0 File created by script
     ENDCOMMENTS  

     END
   $ END OF MODEL FILE
   ```
   *(Thiếu dòng `  END` sẽ khiến ETABS 22.0.0 từ chối toàn bộ file ngay lập tức mà không hiện Import Log.)*
5. **Chỉ dùng từ khóa đã kiểm chứng:** Không tự chế tên khối (`$ ...`) hoặc từ khóa lấy từ SAP2000 (`.s2k`) hay ETABS đời cũ.

---

## 2. Top 10 lỗi AI hay mắc nhất khi tự viết `.e2k` (và cách sửa đúng cho v22.0.0)

| # | Lỗi AI hay viết (SAI trên v22.0.0) | Cú pháp ĐÚNG đã xác thực trên ETABS 22.0.0 |
|:-:|---|---|
| 1 | Kết thúc bằng `$ END OF MODEL FILE` mà **thiếu `  END`** | Phải có `  END` ở dòng ngay trước `$ END OF MODEL FILE` + CRLF cuối file |
| 2 | Dùng `COORDSYSTEM "GLOBAL"` và `GRIDTYPE "PRIMARY" GRIDHIDE "NO"` | Dùng **`GRIDSYSTEM "G1"`** và **`GRID "G1" ... VISIBLE "Yes"  BUBBLELOC "Both"`** |
| 3 | Đặt tên khối sàn là `$ WALL/SLAB/DECK PROPERTIES` | Tách riêng đúng tên khối: **`$ SLAB PROPERTIES`**, **`$ DECK PROPERTIES`**, **`$ WALL PROPERTIES`** |
| 4 | Đặt tên khối tải sàn là `$ AREA OBJECT LOADS` | Dùng đúng tên khối: **`$ SHELL OBJECT LOADS`** |
| 5 | Ghi `TITLE1 "..."` trong `$ CONTROLS` | Chỉ cần dùng **`TITLE2 "..."`** (bản v22 mẫu không dùng `TITLE1`) |
| 6 | Ghi 3 tọa độ `X Y Z` trong `$ POINT COORDINATES` | ETABS quản lý theo tầng nên `POINT` **chỉ có 2 tọa độ `X Y`** trên mặt bằng |
| 7 | Liệt kê tầng từ `Base` lên `StoryN` | Khối `$ STORIES - IN SEQUENCE FROM TOP` bắt buộc xếp **từ tầng mái xuống `Base`** |
| 8 | Nhầm chiều cao/cao độ cột & tường | Cột/tường gán ở **tầng trên**, chỉ số cuối `1` (hoặc `1 1 0 0` với tường) nghĩa là **chân nối xuống 1 tầng bên dưới** |
| 9 | Lệch đơn vị lực (`KN` vs `TONF`) | Chốt rõ `UNITS  "KN"  "M"  "C"` (hoặc `"TONF"  "M"  "C"`) ngay đầu file và đổi toàn bộ `E`, `FC`, `WEIGHTPERVOLUME`, `FVAL` theo đúng hệ đó |
| 10 | Lưu file UTF-8 có BOM hoặc xuống dòng LF (`\n`) | Ghi bằng binary `open(path, "wb")` với `.encode("ascii")` và `"\r\n".join(lines)` |

---

## 3. Quy chuẩn từng khối cú pháp (100% xác thực từ ETABS 22.0.0)

### 3.1. Thông tin chương trình & Điều khiển (`$ PROGRAM INFORMATION`, `$ CONTROLS`)
```text
$ PROGRAM INFORMATION
  PROGRAM  "ETABS"  VERSION "22.0.0"  

$ CONTROLS
  UNITS  "KN"  "M"  "C"  
  TITLE2  "Ten cong trinh khong dau"  
  PREFERENCE  MERGETOL 0.001
  RLLF  METHOD "ASCE7-10"  USEDEFAULTMIN "YES"  
```
- Đơn vị phổ biến:
  - Hệ **kN – m – °C**: `UNITS  "KN"  "M"  "C"` (bê tông: `WEIGHTPERVOLUME 25`, `E 30000000`, tải sàn `4` = 4 kN/m²).
  - Hệ **Tấn lực – m – °C** (như file mẫu Nghĩa Đô): `UNITS  "TONF"  "M"  "C"` (1 TONF ≈ 9.80665 kN → bê tông `WEIGHTPERVOLUME 2.5`, `E 3059148`, tải sàn `0.408` ≈ 4 kN/m²).

---

### 3.2. Tầng (`$ STORIES - IN SEQUENCE FROM TOP`)
Xếp **từ tầng cao nhất xuống `Base`**. Mỗi tầng ghi chiều cao tầng (`HEIGHT`), riêng `Base` ghi cao độ gốc (`ELEV`):
```text
$ STORIES - IN SEQUENCE FROM TOP
  STORY "Story3"  HEIGHT 3.6 
  STORY "Story2"  HEIGHT 3.6 
  STORY "Story1"  HEIGHT 3.6 
  STORY "Base"  ELEV 0 
```
*(Nếu móng sâu hơn cốt 0.000, ví dụ `-1 m`, ghi `STORY "Base"  ELEV -1 `.)*

---

### 3.3. Hệ lưới trục (`$ GRIDS`)
```text
$ GRIDS
  GRIDSYSTEM "G1"  TYPE "CARTESIAN"  BUBBLESIZE 1.25 
  GRID "G1"  LABEL "1"  DIR "X"  COORD 0 VISIBLE "Yes"  BUBBLELOC "Both"  
  GRID "G1"  LABEL "2"  DIR "X"  COORD 6 VISIBLE "Yes"  BUBBLELOC "Both"  
  GRID "G1"  LABEL "A"  DIR "Y"  COORD 0 VISIBLE "Yes"  BUBBLELOC "Both"  
  GRID "G1"  LABEL "B"  DIR "Y"  COORD 5 VISIBLE "Yes"  BUBBLELOC "Both"  
```
- `BUBBLELOC` nhận: `"Both"`, `"Start"`, hoặc `"End"`.

---

### 3.4. Sàn cứng (`$ DIAPHRAGM NAMES`)
```text
$ DIAPHRAGM NAMES
  DIAPHRAGM "D1"    TYPE RIGID
```

---

### 3.5. Vật liệu (`$ MATERIAL PROPERTIES`) & Cốt thép (`$ REBAR DEFINITIONS`)
Các loại vật liệu đã xác thực trong 2 file mẫu (ví dụ quy đổi theo hệ **`KN`, `M`, `C`**):

```text
$ MATERIAL PROPERTIES
  MATERIAL  "B25"    TYPE "Concrete"    GRADE "B25"    WEIGHTPERVOLUME 25
  MATERIAL  "B25"    SYMTYPE "Isotropic"  E 30000000  U 0.2  A 1E-05
  MATERIAL  "B25"    FC 20000
  MATERIAL  "B25"  TIMEDEPCONCCODE "CEBFIP90"  
  MATERIAL  "B25"  HYSTYPE "Concrete"  ENERGYDEGFACT 0 SSTYPE "Mander"  STRAINATFC 0.00202 STRAINATULTIMATE 0.0035 FINALSLOPE -0.1 IOTENSION 0.01 LSTENSION 0.02 CPTENSION 0.05 IOCOMPRESSION 0.003 LSCOMPRESSION 0.006 CPCOMPRESSION 0.015 

  MATERIAL  "A615Gr60"    TYPE "Rebar"    GRADE "Grade 60"    WEIGHTPERVOLUME 76.9729
  MATERIAL  "A615Gr60"    SYMTYPE "Uniaxial"  E 199947979  A 1.17E-05
  MATERIAL  "A615Gr60"  FY 413685  FU 620528 FYE 455054  FUE 682581
  MATERIAL  "A615Gr60"  HYSTYPE "Kinematic"  SSTYPE "Simple"  STRAINATHARDENING 0.01 STRAINATULTIMATE 0.09 FINALSLOPE -0.1 IOTENSION 0.01 LSTENSION 0.02 CPTENSION 0.05 IOCOMPRESSION 0.005 LSCOMPRESSION 0.01 CPCOMPRESSION 0.02 

  MATERIAL  "A992Fy50"    TYPE "Steel"    GRADE "Grade 50"    WEIGHTPERVOLUME 76.9729
  MATERIAL  "A992Fy50"    SYMTYPE "Isotropic"  E 199947979  U 0.3  A 1.17E-05
  MATERIAL  "A992Fy50"  FY 344738  FU 448159 FYE 379212  FUE 492975
  MATERIAL  "A992Fy50"  HYSTYPE "Kinematic"  SSTYPE "Simple"  STRAINATHARDENING 0.015 STRAINATMAXSTRESS 0.11 STRAINATRUPTURE 0.17 FINALSLOPE -0.1 IOTENSION 0.01 LSTENSION 0.02 CPTENSION 0.05 IOCOMPRESSION 0.005 LSCOMPRESSION 0.01 CPCOMPRESSION 0.02 

  MATERIAL  "TuongGach"    TYPE "Masonry"    GRADE "Gach"    WEIGHTPERVOLUME 19.6
  MATERIAL  "TuongGach"    SYMTYPE "Isotropic"  E 1500000  U 0.2  A 0
  MATERIAL  "TuongGach"  FM 2000
  MATERIAL  "TuongGach"  HYSTYPE "Concrete"  ENERGYDEGFACT 0 SSTYPE "Simple"  STRAINATFM 0.0015 STRAINATULTIMATE 0.005 FINALSLOPE -0.1 IOTENSION 0.01 LSTENSION 0.02 CPTENSION 0.05 IOCOMPRESSION 0.003 LSCOMPRESSION 0.006 CPCOMPRESSION 0.015 
  MATERIAL  "TuongGach"  STRAIN -1 STRESS -1 
  MATERIAL  "TuongGach"  STRAIN 0 STRESS 0 POINTID "A"  
  MATERIAL  "TuongGach"  STRAIN 1 STRESS 1 

$ REBAR DEFINITIONS
  REBARDEFINITION  "10"  AREA  7.85E-05 DIA  0.01 
  REBARDEFINITION  "12"  AREA  0.0001131 DIA  0.012 
  REBARDEFINITION  "16"  AREA  0.0002011 DIA  0.016 
  REBARDEFINITION  "20"  AREA  0.0003142 DIA  0.02 
```

---

### 3.6. Tiết diện thanh, sàn, vách và nhãn Pier/Spandrel
```text
$ FRAME SECTIONS
  FRAMESECTION  "C300x300"  MATERIAL "B25"  SHAPE "Concrete Rectangular"  D 0.3 B 0.3 
  FRAMESECTION  "B220x450"  MATERIAL "B25"  SHAPE "Concrete Rectangular"  D 0.45 B 0.22 

$ CONCRETE SECTIONS
  CONCRETESECTION  "B220x450"  LONGBARMATERIAL "A615Gr60"  CONFINEBARMATERIAL "A615Gr60"  TYPE "Beam"  COVERTOP 0.04 COVERBOTTOM 0.04 ATI 0 ABI 0 ATJ 0 ABJ 0 

$ SLAB PROPERTIES
  SHELLPROP  "S120"  PROPTYPE  "Slab"  MATERIAL "B25"  MODELINGTYPE "ShellThin"  SLABTYPE "Slab"  SLABTHICKNESS 0.12 
  SHELLPROP  "PANEL180"  PROPTYPE  "Slab"  MATERIAL "B25"  MODELINGTYPE "Membrane"  ONEWAYLOADDIST "Yes"  SLABTYPE "Slab"  SLABTHICKNESS 0.18 

$ WALL PROPERTIES
  SHELLPROP  "W220"  PROPTYPE  "Wall"  MATERIAL "B25"  MODELINGTYPE "ShellThin"  WALLTHICKNESS 0.22 

$ PIER/SPANDREL NAMES 
  PIERNAME  "P1"  
  SPANDRELNAME  "S1"  
```
- **Lưu ý tiết diện:** `D` là chiều cao tiết diện (theo trục cục bộ 2), `B` là bề rộng (theo trục cục bộ 3). Với dầm `220×450 mm` → `D 0.45 B 0.22`.
- **Lưu ý sàn:**
  - Dùng `MODELINGTYPE "ShellThin"` cho sàn BTCT 2 phương (xem được contour ứng suất/mô men sàn).
  - Dùng `MODELINGTYPE "Membrane"  ONEWAYLOADDIST "Yes"` cho sàn truyền tải 1 phương (sàn panel).

---

### 3.7. Hình học & Liên kết phần tử (`$ POINT COORDINATES`, `$ LINE CONNECTIVITIES`, `$ AREA CONNECTIVITIES`)
Trong ETABS, tọa độ điểm và kết nối thanh/tấm được khai báo **1 lần ở cấp mặt bằng**, sau đó mới gán xuất hiện ở từng tầng tại các khối `ASSIGNS`:

```text
$ POINT COORDINATES
  POINT "1"  0 0 
  POINT "2"  6 0 
  POINT "3"  6 5 
  POINT "4"  0 5 

$ LINE CONNECTIVITIES
  LINE  "C1"  COLUMN  "1"  "1"  1
  LINE  "B1"  BEAM  "1"  "2"  0
  LINE  "L1"  LINE  "1"  "3"  0

$ AREA CONNECTIVITIES
  AREA "F1"  FLOOR  4  "1"  "2"  "3"  "4"  0  0  0  0  
  AREA "W1"  PANEL  4  "1"  "2"  "2"  "1"  1  1  0  0  
```
- **`COLUMN`:** `LINE "C1" COLUMN "p_bot" "p_top" 1` — số `1` cuối nghĩa là đầu dưới nối xuống **1 tầng bên dưới**.
- **`BEAM`:** `LINE "B1" BEAM "p1" "p2" 0` — số `0` nghĩa là nằm cùng 1 tầng.
- **`LINE` (thanh ảo / Null line):** `LINE "L1" LINE "p1" "p2" 0` — kết hợp `SECTION "NONE"` để gán tải tường xây trực tiếp lên sàn.
- **`FLOOR` (sàn):** `AREA "F1" FLOOR <n_dinh> "p1" ... "pn" 0 ... 0` — thứ tự đỉnh **ngược chiều kim đồng hồ** trên mặt bằng để trục cục bộ 3 hướng lên `+Z`.
- **`PANEL` (vách/tường đứng):** `AREA "W1" PANEL 4 "p1" "p2" "p2" "p1" 1 1 0 0` — 2 điểm đầu (`1 1`) nằm ở chân tường (tầng dưới), 2 điểm sau (`0 0`) nằm ở đỉnh tường (tầng gán).

---

### 3.8. Gán điều kiện biên & tiết diện theo tầng (`$ POINT ASSIGNS`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS`)
```text
$ POINT ASSIGNS
  POINTASSIGN  "1"  "Base"  RESTRAINT "UX UY UZ RX RY RZ"  
  POINTASSIGN  "2"  "Base"  RESTRAINT "UX UY UZ"  
  POINTASSIGN  "3"  "Story1"  USERJOINT  "Yes"  

$ LINE ASSIGNS
  LINEASSIGN  "C1"  "Story1"  SECTION "C300x300"  MINNUMSTA 3 AUTOMESH "YES"  MESHATINTERSECTIONS "YES"  
  LINEASSIGN  "B1"  "Story1"  SECTION "B220x450"  CARDINALPT 8  MAXSTASPC 0.5 AUTOMESH "YES"  MESHATINTERSECTIONS "YES"  
  LINEASSIGN  "L1"  "Story1"  SECTION "NONE"  MAXSTASPC 0.5 AUTOMESH "YES"  MESHATINTERSECTIONS "YES"  

$ AREA ASSIGNS
  AREAASSIGN  "F1"  "Story1"  SECTION "S120"  OBJMESHTYPE "DEFAULT"  ADDRESTRAINT "No"  CARDINALPOINT "TOP"  TRANSFORMSTIFFNESSFOROFFSETS "No"  
  AREAASSIGN  "W1"  "Story1"  SECTION "W220"  PIER  "P1"  OBJMESHTYPE "DEFAULT"  ADDRESTRAINT "Yes"  CARDINALPOINT "MIDDLE"  TRANSFORMSTIFFNESSFOROFFSETS "No"  
```
- **Chân cột:** `"UX UY UZ RX RY RZ"` = **ngàm**; `"UX UY UZ"` = **khớp**.
- **Điểm đặt tiết diện (`CARDINALPT`):** `8` = Top Center (mặt trên dầm trùng cao độ tầng), `5` = Middle Center (tâm tiết diện).

---

### 3.9. Tải trọng (`$ LOAD PATTERNS`, `$ FRAME OBJECT LOADS`, `$ SHELL OBJECT LOADS`)
```text
$ LOAD PATTERNS
  LOADPATTERN "DEAD"  TYPE  "Dead"  SELFWEIGHT  1
  LOADPATTERN "SDL"  TYPE  "Super Dead"  SELFWEIGHT  0
  LOADPATTERN "LIVE"  TYPE  "Live"  SELFWEIGHT  0
  LOADPATTERN "WX"  TYPE  "Wind"  SELFWEIGHT  0
  LOADPATTERN "WY"  TYPE  "Wind"  SELFWEIGHT  0

$ POINT OBJECT LOADS

$ FRAME OBJECT LOADS
  LINELOAD  "B1"  "Story1"  TYPE "UNIFF"  DIR "GRAV"  LC "SDL"  FVAL 8.5
  LINELOAD  "B1"  "Story1"  TYPE "UNIFF"  DIR "X"  LC "WX"  FVAL 5
  LINELOAD  "B1"  "Story1"  TYPE "TRAPF"  DIR "Y"  LC "WY"  FSTART 2.5  FEND 2.5  RDSTART 0  RDEND 1  

$ SHELL OBJECT LOADS
  AREALOAD  "F1"  "Story1"  TYPE "UNIFF"  DIR "GRAV"  LC "SDL"  FVAL 1
  AREALOAD  "F1"  "Story1"  TYPE "UNIFF"  DIR "GRAV"  LC "LIVE"  FVAL 4
```
- **Chiều tải (`DIR`):**
  - `"GRAV"`: phương trọng lực (hướng xuống `-Z` khi `FVAL > 0`).
  - `"X"`, `"Y"`: phương trục tổng thể `+X`, `+Y` (dùng số âm cho chiều ngược lại `-X`, `-Y`).
- **Kiểu tải thanh (`TYPE`):**
  - `"UNIFF"`: tải phân bố đều suốt chiều dài thanh (`FVAL`).
  - `"TRAPF"`: tải phân bố hình thang/đoạn theo tỷ lệ tương đối `RDSTART` (`0..1`) → `RDEND` (`0..1`) với giá trị `FSTART` → `FEND`.

---

### 3.10. Thiết lập phân tích, nguồn khối lượng, hàm động & Trường hợp tải (`$ ANALYSIS OPTIONS`, `$ MASS SOURCE`, `$ FUNCTIONS`, `$ LOAD CASES`)
```text
$ ANALYSIS OPTIONS
  ACTIVEDOF "UX UY UZ RX RY RZ"  
  MODELHINGESINLINKS "Yes"  HINGEDAMPINGOPTION "KT"  
  PDELTA  METHOD "NONE"  
  AUTOMESHOPTIONS  MESHTYPE  "GENERAL"  FLOORMESHMAXSIZE  1.25 WALLMESHMAXSIZE  1 

$ MASS SOURCE
  MASSSOURCE  "MsSrc1"    INCLUDEELEMENTS "No"    INCLUDEADDEDMASS "No"    INCLUDELOADS "Yes"    INCLUDEMOVE "No"    INCLUDELATERALMASS "Yes"    INCLUDEVERTICALMASS "No"    LUMPATSTORIES "Yes"    ISDEFAULT "Yes"  
  MASSSOURCELOAD  "MsSrc1"  "DEAD"  1 
  MASSSOURCELOAD  "MsSrc1"  "SDL"  1 
  MASSSOURCELOAD  "MsSrc1"  "LIVE"  0.5 

$ FUNCTIONS
  FUNCTION "RampTH"  FUNCTYPE "HISTORY"  HISTTYPE "USER"  
  FUNCTION "RampTH"  TIMEVAL "0  0  1  1  4  1"  
  FUNCTION "UnifRS"  FUNCTYPE "SPECTRUM"  DAMPRATIO 0.05  SPECTYPE "USER"  
  FUNCTION "UnifRS"  TIMEVAL "0  1  1  1"  

$ LOAD CASES
  LOADCASE "Modal"  TYPE  "Modal - Eigen"  INITCOND  "PRESET"  
  LOADCASE "Modal"  MAXMODES  12 MINMODES  1 EIGENSHIFTFREQ  0 EIGENCUTOFF  0 EIGENTOL  1E-09 
  LOADCASE "DEAD"  TYPE  "Linear Static"  INITCOND  "PRESET"  
  LOADCASE "DEAD"  LOADPAT  "DEAD"  SF  1 
  LOADCASE "SDL"  TYPE  "Linear Static"  INITCOND  "PRESET"  
  LOADCASE "SDL"  LOADPAT  "SDL"  SF  1 
  LOADCASE "LIVE"  TYPE  "Linear Static"  INITCOND  "PRESET"  
  LOADCASE "LIVE"  LOADPAT  "LIVE"  SF  1 
  LOADCASE "WX"  TYPE  "Linear Static"  INITCOND  "PRESET"  
  LOADCASE "WX"  LOADPAT  "WX"  SF  1 
```
*(Nếu chỉ phân tích tĩnh tuyến tính và không cần dao động riêng, có thể bỏ hẳn khối `$ MASS SOURCE`, `$ FUNCTIONS` và `LOADCASE "Modal"` cho gọn và chạy nhanh hơn.)*

---

### 3.11. Khối cuối bắt buộc (`$ DIMENSION LINES`, `$ PROJECT INFORMATION`, `$ LOG`, `END`)
```text
$ DIMENSION LINES
  DIMLINE DEFAULTSYSTEM G1

$ PROJECT INFORMATION
  PROJECTINFO    MODELNAME "TenMoHinh"  

$ LOG
  STARTCOMMENTS  
ETABS Ultimate  22.0.0 File created by script
  ENDCOMMENTS  

  END
$ END OF MODEL FILE
```

---

## 4. Ghi chú trung thực về 2 mục CHƯA có trong 2 file mẫu Nghĩa Đô (`COMBO` & `POINTLOAD`)

Trong cả 2 file mẫu thực tế `A23-NGHIA DO.$et` và `C8-DN1 NGHIA DO.$et`:
- Khối `$ POINT OBJECT LOADS` đều **trống** (không có dòng `POINTLOAD` nào).
- Không có khối **`$ LOAD COMBINATIONS`** (không có dòng `COMBO` nào).

Do nguyên tắc **không đoán bừa cú pháp chưa xác thực trên v22.0.0**, khi cần tổ hợp tải hoặc tải tập trung:

### Phương án A — Dùng ngay cú pháp 100% đã xác thực (không cần đoán)
1. **Thay cho Combo cộng tuyến tính (`Linear Add`):** Khai báo trực tiếp một `LOADCASE` kiểu `"Linear Static"` gộp nhiều `LOADPAT` với hệ số `SF` (cho kết quả nội lực/chuyển vị giống hệt combo tuyến tính):
   ```text
   $ LOAD CASES
     LOADCASE "TH1_TT"  TYPE  "Linear Static"  INITCOND  "PRESET"  
     LOADCASE "TH1_TT"  LOADPAT  "DEAD"  SF  1.1 
     LOADCASE "TH1_TT"  LOADPAT  "SDL"  SF  1.1 
     LOADCASE "TH1_TT"  LOADPAT  "LIVE"  SF  1.2 
     LOADCASE "TH1_TT"  LOADPAT  "WX"  SF  1.2 
   ```
2. **Thay cho lực ngang tại nút:** Gán `LINELOAD` phân bố đều (`UNIFF`) theo `DIR "X"` hoặc `DIR "Y"` dọc theo dầm biên đón gió (đã xác thực trên ETABS 22.0.0).

### Phương án B — Bổ sung mẫu thật `COMBO` / `POINTLOAD` (mất 30 giây nếu sau này cần)
Khi nào dự án mới cần đúng khối `$ LOAD COMBINATIONS` (ví dụ tổ hợp `Envelope` để thiết kế cốt thép) hoặc `$ POINT OBJECT LOADS` (lực nút):
1. Trong ETABS 22.0.0, tạo đúng **1 tổ hợp** (*Define > Load Combinations*) và gán **1 lực nút** (*Assign > Joint Loads > Force*).
2. Bấm **File > Export > ETABS .e2k Text File…** → mở file vừa xuất bằng Notepad.
3. Chép nguyên văn 2–3 dòng trong `$ LOAD COMBINATIONS` và `$ POINT OBJECT LOADS` dán vào mục này để AI nhân bản hàng loạt 100% chính xác.

---

## 5. Checklist kiểm tra tự động bằng Python trước khi Import vào ETABS

Luôn yêu cầu AI viết kèm hàm kiểm tra 6 điều kiện này ngay sau khi xuất `.e2k`:

1. `not raw.startswith(b"\xef\xbb\xbf")` — không có UTF-8 BOM.
2. `raw.decode("ascii")` thành công — 100% ASCII thuần, không dính dấu tiếng Việt.
3. Chỉ dùng CRLF (`\r\n`), không lẫn LF đơn (`\n`).
4. Kết thúc đúng bằng `b"\r\n  END\r\n$ END OF MODEL FILE\r\n"`.
5. Dùng `GRIDSYSTEM`, `$ SLAB PROPERTIES`, `$ SHELL OBJECT LOADS` (không dùng tên khối đời cũ).
6. Kiểm đếm đúng số lượng: `STORY`, `POINT`, `LINEASSIGN` (cột, dầm), `AREAASSIGN` (sàn, vách), `POINTASSIGN` (gối tựa tại `Base`), tải trọng.

---

## 6. Prompt mẫu để đưa cho AI ở các lần sau

Copy đoạn prompt dưới đây, đính kèm file `HuongDan_TaoFile_E2K_ETABS22.md` và điền thông số công trình của bạn:

```text
Hãy viết script Python sinh file .e2k chuẩn ETABS Ultimate 22.0.0 tuân thủ TUYỆT ĐỐI mọi quy tắc, tên khối, từ khóa và checklist kiểm tra trong file đính kèm `HuongDan_TaoFile_E2K_ETABS22.md`.
KHÔNG dùng bất kỳ từ khóa nào ngoài các từ khóa đã được xác thực trong hướng dẫn. Nếu yêu cầu của tôi cần thành phần chưa có cú pháp xác thực (ví dụ COMBO Envelope hoặc POINTLOAD), hãy hỏi tôi cung cấp 1 dòng mẫu xuất từ ETABS 22.0.0 trước, không tự đoán.

Thông số công trình cần tạo:
- Đường dẫn lưu file: <điền đường dẫn .e2k>
- Đơn vị: KN, M, C (hoặc TONF, M, C)
- Lưới trục X: <tên trục và tọa độ m, ví dụ 1..4: 0, 6, 12, 18>
- Lưới trục Y: <tên trục và tọa độ m, ví dụ A..E: 0, 5, 10, 15, 20>
- Số tầng & chiều cao tầng: <ví dụ 3 tầng, mỗi tầng 3.6 m, Base = 0>
- Vật liệu: <ví dụ bê tông B25: gamma=25 kN/m3, E=30000000 kN/m2, fc=20000 kN/m2>
- Tiết diện:
  + Cột: <ví dụ C300x300>
  + Dầm: <ví dụ B220x450>
  + Sàn: <ví dụ S120 dày 0.12 m, ShellThin>
  + Vách (nếu có): <ví dụ W220 tại các trục ...>
- Liên kết chân cột tại Base: <Ngàm "UX UY UZ RX RY RZ" hoặc Khớp "UX UY UZ">
- Tải trọng:
  + DEAD: tự trọng (SELFWEIGHT 1)
  + SDL: <ví dụ 1 kN/m2 trên sàn>
  + LIVE: <ví dụ 4 kN/m2 trên sàn>
  + Tải ngang WX/WY: <giá trị phân bố trên dầm biên đón gió>
- Load Cases cần có: <ví dụ chỉ 4 case tĩnh DEAD, SDL, LIVE, WX; có cần Modal/tổ hợp Linear Static không>
```
