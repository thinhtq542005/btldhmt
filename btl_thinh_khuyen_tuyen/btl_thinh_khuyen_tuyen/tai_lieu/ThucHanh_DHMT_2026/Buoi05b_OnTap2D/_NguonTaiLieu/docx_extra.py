"""Phần bổ sung cho docxlib: khối mã, hình, hoàn thiện bảng (lấy từ build_docx5ct.py của phiếu Lab 05)."""
import os
from docxlib import *
from docxlib import W, body, doc
from lxml import etree
from docx.shared import Cm
from docx.enum.text import WD_ALIGN_PARAGRAPH

FIG = os.path.join(os.path.dirname(os.path.abspath(__file__)), "fig")
_fig_no = [0]


def code(text):
    p = etree.Element(W + "p")
    ppr = etree.SubElement(p, W + "pPr")
    sp = etree.SubElement(ppr, W + "spacing"); sp.set(W + "before", "60"); sp.set(W + "after", "120"); sp.set(W + "line", "240"); sp.set(W + "lineRule", "auto")
    ind = etree.SubElement(ppr, W + "ind"); ind.set(W + "left", "113"); ind.set(W + "right", "113")
    shd = etree.SubElement(ppr, W + "shd"); shd.set(W + "val", "clear"); shd.set(W + "color", "auto"); shd.set(W + "fill", "F3F4F6")
    lines = text.strip("\n").split("\n")
    for i, line in enumerate(lines):
        assert len(line) <= 80, (len(line), line)
        r = etree.SubElement(p, W + "r")
        rpr = etree.SubElement(r, W + "rPr")
        f = etree.SubElement(rpr, W + "rFonts")
        for k in ("ascii", "hAnsi", "cs", "eastAsia"): f.set(W + k, "Consolas")
        sz = etree.SubElement(rpr, W + "sz"); sz.set(W + "val", "18")
        szc = etree.SubElement(rpr, W + "szCs"); szc.set(W + "val", "18")
        t = etree.SubElement(r, W + "t"); t.text = line
        t.set("{http://www.w3.org/XML/1998/namespace}space", "preserve")
        if i < len(lines) - 1: etree.SubElement(r, W + "br")
    body.insert(len(body) - 1, p)


def figure(name, width_cm, caption):
    _fig_no[0] += 1
    doc.add_picture(os.path.join(FIG, name), width=Cm(width_cm))
    pic = doc.paragraphs[-1]
    pic.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pic.paragraph_format.keep_with_next = True
    el = pic._p; body.remove(el); body.insert(len(body) - 1, el)
    para("ref", f"Hình {_fig_no[0]}. {caption}")
    return _fig_no[0]


def finish(out):
    for tbl in body.iter(W + "tbl"):
        rows = tbl.findall(W + "tr")
        trpr = rows[0].find(W + "trPr")
        if trpr is None:
            trpr = etree.SubElement(rows[0], W + "trPr"); rows[0].remove(trpr); rows[0].insert(0, trpr)
        etree.SubElement(trpr, W + "tblHeader")
        for tr in rows[:-1]:
            for pp in tr.iter(W + "p"):
                ppr = pp.find(W + "pPr")
                if ppr is None:
                    ppr = etree.Element(W + "pPr"); pp.insert(0, ppr)
                if ppr.find(W + "keepNext") is None: ppr.insert(0, etree.Element(W + "keepNext"))
    doc.save(out); print("saved", out)


def header(title, subtitle):
    para("school", "TRƯỜNG ĐẠI HỌC XÂY DỰNG HÀ NỘI – NCM TIN HỌC XÂY DỰNG")
    para("course", "Học phần: ĐỒ HỌA MÁY TÍNH – Giảng viên: ThS. Nguyễn Văn Hải (hainv1@huce.edu.vn)")
    para("title", title); para("subtitle", subtitle)


PERSONAL = ("**Số liệu cá nhân.** Bỏ hai chữ số cuối của mã sinh viên (hai chữ số này là số khóa, cả lớp giống nhau). Trong phần còn lại, "
            "gọi **a** là chữ số cuối cùng và **b** là chữ số kề trước. Ví dụ MSSV 0123469 → bỏ 69 → 01234 → a = 4, b = 3. "
            "Ký hiệu “mod” là phép chia lấy dư: 7 mod 3 = 1.")
