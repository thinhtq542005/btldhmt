import numpy as np, matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt
fig, ax = plt.subplots(figsize=(7.6, 4.6))
A=np.array([0,0.]); B=np.array([0,4.]); e=0.9; z=0.9; w=z/2
u=(B-A)/np.linalg.norm(B-A); n=np.array([-u[1],u[0]]); M=(A+B)/2
P=[A-e*u, M-w*u, M-(w/2)*u+z*n, M+(w/2)*u-z*n, M+w*u, B+e*u]
ax.fill_between([-3.6,0],0,4,color="#EEEEEE"); ax.plot([-3.6,0],[0,0],color="black",lw=3); ax.plot([-3.6,0],[4,4],color="black",lw=3)
ax.plot([p[0] for p in P],[p[1] for p in P],color="black",lw=1.6)
ax.text(-2.3,3.2,"sàn\n(phần được vẽ)",ha="center",va="center",fontsize=12)
lab=["Q₀ = A − e·u","Q₁ = M − w·u","Q₂ = M − (w/2)·u + z·n","Q₃ = M + (w/2)·u − z·n","Q₄ = M + w·u","Q₅ = B + e·u"]
ty=[-0.9,0.55,1.25,2.75,3.45,4.9]
for p,l,y in zip(P,lab,ty):
    ax.plot(*p,"o",color="#C62828",ms=6,zorder=5)
    ax.plot([p[0],2.0],[p[1],y],color="#C62828",lw=0.7,ls=":"); ax.text(2.1,y,l,fontsize=12.5,color="#C62828",va="center")
for p,l,dx in ((A,"A",-0.18),(B,"B",-0.18),(M,"M",-0.25)):
    ax.plot(*p,"s",color="#1A3D7C",ms=6,zorder=6); ax.text(p[0]+dx,p[1]+(0.22 if l!="M" else 0.45),l,fontsize=13,color="#1A3D7C",ha="right",weight="bold")
ax.annotate("",(-2.6,1.7),(-2.6,0.6),arrowprops=dict(arrowstyle="->",color="#1A3D7C",lw=2.2)); ax.text(-2.45,1.25,"u = (B − A)/|B − A|",fontsize=12,color="#1A3D7C",va="center")
ax.annotate("",(-3.5,0.6),(-2.6,0.6),arrowprops=dict(arrowstyle="->",color="#2E7D32",lw=2.2)); ax.text(-3.05,0.32,"n = (−u_y; u_x)",fontsize=12,color="#2E7D32",ha="center")
ax.set_xlim(-3.9,6.0); ax.set_ylim(-1.3,5.3); ax.set_aspect("equal"); ax.axis("off")
fig.tight_layout(); fig.savefig("fig/breakline.png",dpi=170)
