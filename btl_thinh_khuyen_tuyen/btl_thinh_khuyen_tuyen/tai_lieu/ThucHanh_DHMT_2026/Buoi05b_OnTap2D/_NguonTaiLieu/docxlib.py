"""Thư viện tạo phiếu/đề (nhân bản định dạng PhieuThucHanh_Lab02.docx). Mỗi tài liệu chạy trong một tiến trình riêng."""
import copy, os, re
import docx
from docx.oxml.ns import qn
from lxml import etree

SRC = os.path.join(os.path.dirname(os.path.abspath(__file__)), "tpl_phieu.docx")  # mẫu định dạng: phiếu Lab 02
W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"

doc = docx.Document(SRC)
body = doc.element.body
els = list(body)
tpl = {"school": els[0], "course": els[1], "title": els[2], "subtitle": els[3], "h1": els[4], "bullet": els[5],
       "h2": els[11], "num": els[15], "para": els[27], "ref": els[41], "caption": els[29]}
tbl_tpl = copy.deepcopy(els[12])
sect = els[-1]
for e in els[:-1]:
    body.remove(e)

# --- danh sách đánh số: mỗi danh sách một w:num mới bắt đầu lại từ 1 (dùng abstractNum 3, kiểu "%1.")
numbering = doc.part.numbering_part.element
next_num = [100]


def new_num():
    next_num[0] += 1
    n = etree.SubElement(numbering, W + "num"); n.set(W + "numId", str(next_num[0]))
    a = etree.SubElement(n, W + "abstractNumId"); a.set(W + "val", "3")
    o = etree.SubElement(n, W + "lvlOverride"); o.set(W + "ilvl", "0")
    so = etree.SubElement(o, W + "startOverride"); so.set(W + "val", "1")
    return next_num[0]


def run_clone(r_tpl, text, bold=None, italic=None, mono=False):
    r = copy.deepcopy(r_tpl)
    for t in r.findall(W + "t"): r.remove(t)
    rpr = r.find(W + "rPr")
    if rpr is None:
        rpr = etree.SubElement(r, W + "rPr"); r.remove(rpr); r.insert(0, rpr)
    for tag, on in (("b", bold), ("bCs", bold), ("i", italic), ("iCs", italic)):
        if on is None: continue
        el = rpr.find(W + tag)
        if on and el is None: etree.SubElement(rpr, W + tag)
        if not on and el is not None: rpr.remove(el)
    if mono:
        f = rpr.find(W + "rFonts")
        for k in ("ascii", "hAnsi", "cs", "eastAsia"): f.set(W + k, "Consolas")
        sz = rpr.find(W + "sz")
        if sz is not None: sz.set(W + "val", "24")
    t = etree.SubElement(r, W + "t"); t.text = text
    t.set("{http://www.w3.org/XML/1998/namespace}space", "preserve")
    return r


def para(kind, text, numId=None):
    """text hỗ trợ **đậm** và `mã`."""
    p = copy.deepcopy(tpl[kind])
    runs = p.findall(W + "r")
    r_tpl = runs[0]
    for r in runs: p.remove(r)
    if numId is not None:
        p.find(W + "pPr").find(W + "numPr").find(W + "numId").set(W + "val", str(numId))
    for tok in re.split(r"(\*\*.+?\*\*|`.+?`)", text):
        if not tok: continue
        if tok.startswith("**"): p.append(run_clone(r_tpl, tok[2:-2], bold=True))
        elif tok.startswith("`"): p.append(run_clone(r_tpl, tok[1:-1], mono=True))
        else: p.append(run_clone(r_tpl, tok))
    body.insert(len(body) - 1, p)
    return p


def numbered(items):
    nid = new_num()
    for it in items: para("num", it, numId=nid)


def bullets(items):
    for it in items: para("bullet", it)


def table(rows, widths):
    """Nhân bản bảng mẫu: hàng 0 = tiêu đề (nền 003366), các hàng sau = nội dung."""
    t = copy.deepcopy(tbl_tpl)
    trs = t.findall(W + "tr")
    hdr_tr, body_tr = trs[0], trs[1]
    for tr in trs: t.remove(tr)
    total = sum(widths)
    t.find(W + "tblPr").find(W + "tblW").set(W + "w", str(total))
    grid = t.find(W + "tblGrid")
    for g in list(grid): grid.remove(g)
    for w in widths:
        g = etree.SubElement(grid, W + "gridCol"); g.set(W + "w", str(w))
    for ri, row in enumerate(rows):
        src = hdr_tr if ri == 0 else body_tr
        tr = copy.deepcopy(src)
        tcs = tr.findall(W + "tc")
        tc_tpl = tcs[-1] if ri else tcs[0]
        for tc in tcs: tr.remove(tc)
        for ci, text in enumerate(row):
            tc = copy.deepcopy(tc_tpl if ri else tcs[0])
            tc.find(W + "tcPr").find(W + "tcW").set(W + "w", str(widths[ci]))
            ps = tc.findall(W + "p")
            for extra in ps[1:]: tc.remove(extra)
            p = ps[0]
            rs = p.findall(W + "r")
            r_tpl = rs[0]
            for r in rs: p.remove(r)
            p.append(run_clone(r_tpl, text))
            tr.append(tc)
        t.append(tr)
    body.insert(len(body) - 1, t)


