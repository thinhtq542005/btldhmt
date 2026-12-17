"""Dựng phiếu thực hành / hướng dẫn (Word) cho Lab 10–16 bằng python-docx."""
import re
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

NAVY = RGBColor(0x00, 0x33, 0x66); ORANGE = RGBColor(0xB3, 0x54, 0x0F); GRAY = RGBColor(0x59, 0x59, 0x59)
FONT, MONO = "Times New Roman", "Consolas"


def _shade(el, fill):
    pr = el.get_or_add_tcPr() if hasattr(el, "get_or_add_tcPr") else el.get_or_add_pPr()
    shd = OxmlElement("w:shd"); shd.set(qn("w:val"), "clear"); shd.set(qn("w:color"), "auto"); shd.set(qn("w:fill"), fill); pr.append(shd)


class Phieu:
    def __init__(self, lab, title, buoi, time="3 tiết"):
        self.d = d = Document()
        s = d.sections[0]; s.page_width, s.page_height = Cm(21), Cm(29.7)
        s.left_margin, s.right_margin, s.top_margin, s.bottom_margin = Cm(2.2), Cm(2), Cm(2), Cm(2)
        st = d.styles["Normal"]; st.font.name = FONT; st.font.size = Pt(12)
        st.element.rPr.rFonts.set(qn("w:eastAsia"), FONT)
        st.paragraph_format.space_after = Pt(4); st.paragraph_format.line_spacing = 1.15
        t = d.add_table(rows=1, cols=2); t.alignment = WD_TABLE_ALIGNMENT.CENTER
        a, b = t.rows[0].cells
        self._cell(a, ["TRƯỜNG ĐẠI HỌC XÂY DỰNG HÀ NỘI", "KHOA CÔNG NGHỆ THÔNG TIN", "NCM Tin học Xây dựng"], [True, True, False])
        self._cell(b, ["Học phần: ĐỒ HỌA MÁY TÍNH", buoi, "GV: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn"], [True, False, False])
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_before = Pt(10)
        r = p.add_run(lab.upper()); r.bold = True; r.font.size = Pt(15); r.font.color.rgb = NAVY
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(title); r.bold = True; r.font.size = Pt(14)
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(f"Thời lượng: {time}  •  Họ tên: ……………………………  MSSV: ……………  Lớp: …………"); r.font.size = Pt(11); r.font.color.rgb = GRAY
        self.footer(lab)

    def footer(self, lab):
        p = self.d.sections[0].footer.paragraphs[0]; p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(f"Đồ họa máy tính – {lab} – trang "); r.font.size = Pt(10); r.font.color.rgb = GRAY
        for tag, txt in (("begin", None), (None, "PAGE"), ("end", None)):
            run = p.add_run(); run.font.size = Pt(10)
            if tag:
                f = OxmlElement("w:fldChar"); f.set(qn("w:fldCharType"), tag); run._r.append(f)
            else:
                i = OxmlElement("w:instrText"); i.set(qn("xml:space"), "preserve"); i.text = txt; run._r.append(i)

    def _cell(self, cell, lines, bolds):
        cell.paragraphs[0].text = ""
        for k, (l, b) in enumerate(zip(lines, bolds)):
            p = cell.paragraphs[0] if k == 0 else cell.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(0)
            r = p.add_run(l); r.bold = b; r.font.size = Pt(11)

    def _runs(self, p, text, size=None, color=None):
        """**đậm**, `mã` trong dòng."""
        for part in re.split(r"(\*\*.+?\*\*|`.+?`)", text):
            if not part: continue
            if part.startswith("**"):
                r = p.add_run(part[2:-2]); r.bold = True
            elif part.startswith("`"):
                r = p.add_run(part[1:-1]); r.font.name = MONO; r._element.rPr.rFonts.set(qn("w:eastAsia"), MONO); r.font.size = Pt(10.5)
                r.font.color.rgb = RGBColor(0xA3, 0x15, 0x15); continue
            else:
                r = p.add_run(part)
            if size: r.font.size = Pt(size)
            if color: r.font.color.rgb = color

    def h(self, text):
        p = self.d.add_paragraph(); p.paragraph_format.space_before = Pt(10); p.paragraph_format.keep_with_next = True
        r = p.add_run(text); r.bold = True; r.font.size = Pt(13); r.font.color.rgb = NAVY
        pPr = p._p.get_or_add_pPr(); bd = OxmlElement("w:pBdr"); b = OxmlElement("w:bottom")
        for k, v in (("val", "single"), ("sz", "6"), ("space", "1"), ("color", "003366")): b.set(qn("w:" + k), v)
        bd.append(b); pPr.append(bd)

    def p(self, text, indent=0):
        p = self.d.add_paragraph(); p.paragraph_format.left_indent = Cm(indent); self._runs(p, text); return p

    def b(self, *items, indent=0.6):
        for t in items:
            p = self.d.add_paragraph(style="List Bullet"); p.paragraph_format.left_indent = Cm(indent + 0.6)
            p.paragraph_format.space_after = Pt(2); self._runs(p, t)

    def step(self, n, title):
        p = self.d.add_paragraph(); p.paragraph_format.space_before = Pt(8); p.paragraph_format.keep_with_next = True
        r = p.add_run(f"Bước {n}. "); r.bold = True; r.font.color.rgb = ORANGE
        r = p.add_run(title); r.bold = True

    def code(self, text):
        t = self.d.add_table(rows=1, cols=1); t.alignment = WD_TABLE_ALIGNMENT.CENTER
        c = t.rows[0].cells[0]; _shade(c._tc, "F2F2F2")
        lines = text.strip("\n").split("\n")
        for k, l in enumerate(lines):
            p = c.paragraphs[0] if k == 0 else c.add_paragraph()
            p.paragraph_format.space_after = Pt(0); p.paragraph_format.line_spacing = 1.0
            r = p.add_run(l if l else " "); r.font.name = MONO; r._element.rPr.rFonts.set(qn("w:eastAsia"), MONO); r.font.size = Pt(9.5)
        self.d.add_paragraph().paragraph_format.space_after = Pt(0)

    def check(self, text):
        p = self.d.add_paragraph(); p.paragraph_format.left_indent = Cm(0.6)
        r = p.add_run("✔ Kiểm tra: "); r.bold = True; r.font.color.rgb = RGBColor(0x2E, 0x7D, 0x32)
        self._runs(p, text)

    def note(self, text):
        p = self.d.add_paragraph(); p.paragraph_format.left_indent = Cm(0.6)
        r = p.add_run("Lưu ý: "); r.bold = True; r.font.color.rgb = RGBColor(0xC6, 0x28, 0x28)
        self._runs(p, text)

    def table(self, rows, widths=None):
        t = self.d.add_table(rows=len(rows), cols=len(rows[0])); t.style = "Table Grid"; t.alignment = WD_TABLE_ALIGNMENT.CENTER
        for i, row in enumerate(rows):
            for j, v in enumerate(row):
                c = t.rows[i].cells[j]; c.paragraphs[0].paragraph_format.space_after = Pt(0)
                if widths: c.width = Cm(widths[j])
                if i == 0:
                    _shade(c._tc, "003366"); r = c.paragraphs[0].add_run(str(v)); r.bold = True; r.font.color.rgb = RGBColor(255, 255, 255); r.font.size = Pt(11)
                else:
                    self._runs(c.paragraphs[0], str(v), size=11)
        self.d.add_paragraph().paragraph_format.space_after = Pt(0)

    def blank(self, label, lines=2):
        self.p(label)
        for _ in range(lines):
            p = self.d.add_paragraph("…" * 78); p.paragraph_format.space_after = Pt(2); p.runs[0].font.color.rgb = GRAY

    def save(self, path):
        self.d.save(path); print("saved", path)


PERSONAL = ("**Số liệu cá nhân.** Bỏ hai chữ số cuối của mã sinh viên (hai chữ số này là số khóa, cả lớp giống nhau). "
            "Trong phần còn lại, gọi **a** là chữ số cuối cùng và **b** là chữ số kề trước. Ví dụ MSSV 0123468 → bỏ 68 → 01234 → a = 4, b = 3.")
SUBMIT = "Nộp trên LMS (lms.huce.edu.vn) trước buổi học kế tiếp: một tệp PDF (ảnh chụp bài tính tay + ảnh màn hình) và mã nguồn đã xóa thư mục `bin/`, `obj/`, `.vs/`."
