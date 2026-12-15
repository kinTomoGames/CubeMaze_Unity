Shader "CubeMaze/Aster Relay" {
 Properties { _Pulse ("Light animation", Range(0,1)) = 1 }
 SubShader {
 Tags { "RenderType"="Opaque" "Queue"="Geometry" }
 Pass {
 Cull Back
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 float _Pulse;
 struct input { float4 p:POSITION; float3 n:NORMAL; float4 tint:COLOR; float2 mode:TEXCOORD0; float4 edges:TEXCOORD1; };
 struct varyingData { float4 clip:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float4 tint:COLOR; float2 mode:TEXCOORD2; float4 edges:TEXCOORD3; float3 eye:TEXCOORD4; };
 varyingData vert(input a){
   varyingData o; o.clip=UnityObjectToClipPos(a.p); o.p=a.p.xyz; o.n=a.n; o.tint=a.tint;
   o.mode=a.mode;o.edges=a.edges;
   o.eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz-a.p.xyz;
   return o;
 }
 float hash(float2 p){float3 q=frac(p.xyx*float3(.1031,.103,.0973));q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float noise(float2 p){
   float2 k=floor(p),u=frac(p);u=u*u*(3.-2.*u);
   return lerp(lerp(hash(k),hash(k+float2(1,0)),u.x),lerp(hash(k+float2(0,1)),hash(k+1),u.x),u.y);
 }
 float wave(float2 p){return noise(p)*.55+noise(p*2.4)*.28+noise(p*5.7)*.12+noise(p*13.)*.05;}
 float stripe(float d,float w){return 1.-smoothstep(w,w+.012,abs(d));}
 float glow(float d,float radius){return exp2(-abs(d)/radius);}
 float3 spectrum(float2 pos){
   float blend=smoothstep(.22,.78,.5+.5*sin(pos.x*.155-pos.y*.103-.95));
   return lerp(float3(.10,.91,1),float3(.75,.35,1),blend);
 }
 float3 stars(float2 p){
   float2 id=floor(p); float seed=hash(id);
   float2 t=frac(p)-.2-.6*float2(hash(id+1),hash(id+9));
   return step(.82,seed)*glow(length(t),.032)*float3(.65,.87,1)*2;
 }
 float3 sky(float3 d){
   float h=abs(d.y);
   float2 uv=d.xz/(h+.25);
   float f=wave(uv*2.2);
   float3 col=lerp(float3(.028,.048,.155),float3(.27,.29,.64),saturate(1.-h*1.8));
   float ribbon=glow(d.y-.19-.065*sin(d.x*7+f*3)-.08*f,.064);
   col+=ribbon*lerp(float3(.14,.14,.5),float3(.04,.72,.65),saturate(d.x*.8+.52))*(f+.16);
   col+=float3(.39,.19,.27)*glow(h,.058);
   col+=stars(uv*33.)+stars(uv*65.)*.5;
   float3 axis=normalize(float3(-.34,.26,1));
   float3 u=normalize(cross(float3(0,1,0),axis));
   float2 p=float2(dot(d,u),dot(d,cross(axis,u)))/.215;
   if(dot(d,axis)>.79){
     p=mul(float2x2(.945,.327,-.327,.945),p);
     float r=length(p);
     float ring=length(p*float2(1,5.8));
     float3 rc=float3(.96,.7,.95)*(stripe(ring-1.45,.065)*.55+stripe(ring-1.72,.012)+stripe(ring-1.59,.016)+glow(ring-1.5,.17)*.3);
     col+=float3(.36,.54,1)*glow(r-1,.105);
     if(r<1){
       float3 n=float3(p,sqrt(1-r*r));
       float sun=saturate(dot(n,normalize(float3(.9,.46,.06))));
       float bands=wave(float2(p.x*.9,p.y*11.));
       col=lerp(float3(.09,.10,.32),float3(.46,.76,1)+bands*.35,sun);
       col+=float3(.3,.52,.92)*glow(1-r,.04);
     }
     if(r>=1||p.y<0) col+=rc;
   }
   return col;
 }
 // Recessed wall face, instrument graphics and perimeter light guides.
 float3 panel(float x,float y,float3 hue,float zone){
   float a=abs(x);
   float b=abs(y-1.94);
   float chamfer=max(a-1.52,b-1.36)+max(0.,.18-abs((a-1.52)-(b-1.36)))*.5;
   float3 steel=float3(.39,.47,.64)+.18*saturate(y*.24);
   float3 c=steel*(.72+.28*saturate(y*2.));
   if(chamfer<0){
     float k=saturate((y-.8)*.5);
     c=lerp(float3(.045,.074,.16),float3(.145,.205,.385),k);
     c+=hue*(.11*glow(chamfer,.28)+.13*glow(b-1.16,.22));
     float cut=a-.98-max(0.,b-.66)*.70;
     c+=float3(.055,.064,.09)*step(0.,cut);
     c*=1.-.55*stripe(cut,.01);
     float slit=abs(b-1.17);
     c+=hue*(1.32*stripe(slit,.023)+.46*glow(slit,.065))*(1.-smoothstep(1.28,1.34,a));
     c+=hue*(.8*stripe(a-1.38,.018)+.45*glow(a-1.38,.043))*step(b,.58);
     float ticks=step(.32,frac((x+y*.55)*8.))*step(a,.48)*stripe(y-1.02,.035);
     c+=ticks*hue*.7;
     float2 local=float2(x,y-1.94);
     float glyph=abs(a+b-.25);
     if(zone<.34){
       float rr=length(local);
       float sweep=abs(rr-.63);
       float2 ray=local/max(.01,rr);
       float2 r2=float2(ray.x*ray.x-ray.y*ray.y,2.*ray.x*ray.y);
       float2 r4=float2(r2.x*r2.x-r2.y*r2.y,2.*r2.x*r2.y);
       c+=hue*(stripe(sweep,.009)*(.26+.48*step(.12,r4.x))+.12*glow(sweep,.035));
       c+=hue*.56*stripe(rr-.72,.012)*step(.87,abs(r4.y));
       c+=hue*.38*stripe(min(a,b),.006)*step(.43,rr)*step(rr,.8);
     }
     if(zone>.63){
       float rr=length(local);
       float2 tilt=mul(float2x2(.95,.31,-.31,.95),local);
       float band=length(tilt*float2(1,4.5));
       float disk=1.-smoothstep(.47,.49,rr);
       float sun=saturate(.52+tilt.x*1.5+tilt.y*.68);
       c=lerp(c,float3(.022,.046,.129)+stars(local*9.)*.62,.95*(1.-smoothstep(.82,1.04,max(a,b))));
       c=lerp(c,lerp(float3(.055,.065,.17),hue,sun)*(.74+.25*noise(tilt*float2(1.4,31.))),disk);
       c+=hue*glow(rr-.48,.05)*.55;
       if(rr>.48||tilt.y<0.)c+=hue*stripe(band-.78,.033)+.73*stripe(band-.88,.008);
       glyph=9.;
     }
     c+=hue*(.8*stripe(glyph,.013)+.4*glow(glyph,.025)+.9*step(a+b,.085)*step(zone,.63));
     c+=hue*.12*glow(b,.42);
   }
   c*=1.-.7*stripe(chamfer,.036);
   c*=1.-.45*stripe(y-3.62,.022);
   c+=hue*(.72*stripe(y-.25,.033)+.65*glow(y-.25,.082));
   c+=hue*(.72*stripe(y-3.85,.04)+.38*glow(y-3.85,.10));
   return c;
 }
 // Per-cell edge flags (north, east, south, west) mask the virtual reflections.
 float3 deck(float3 p,float3 eye,float4 edges,float3 hue,float goal){
   float2 v=frac(p.xz*.25)*4.-2.;
   float2 a=abs(v);
   float2 nearSide=2.-a;
   float edge=min(nearSide.x,nearSide.y);
   float2 sides=float2(v.x>0?edges.y:edges.w,v.y>0?edges.x:edges.z);
   float2 wall=nearSide+10.*(1.-sides);
   float dist=min(wall.x,wall.y)-.2;
   float3 c=float3(.105,.15,.245)+.032*noise(p.xz*2.);
   c*=1.-.75*stripe(edge,.011);
   float ridge=max(a.x,a.y);
   float seam=max(ridge-1.46,a.x+a.y-2.62);
   c+=float3(.08,.10,.16)*stripe(seam,.012);
   c*=1.-.5*stripe(seam+.04,.012);
   c+=hue*(.6*stripe(dist-.21,.012)+.36*glow(dist-.21,.098)+.15*glow(dist,.55));
   c+=hue*stripe(ridge-.115,.013)*.5;
   c+=hue*step(.53,frac((p.x+p.z)*4.))*stripe(seam-.095,.034)*step(min(a.x,a.y),.41)*.53;
   float2 ray=-eye.xz;
   float2 t=(1.78-sign(ray)*v)/max(abs(ray),.0001);
   float hit=t.x<t.y?(ray.x>0?edges.y:edges.w):(ray.y>0?edges.x:edges.z);
   float height=eye.y*min(t.x,t.y);
   float crossPos=t.x<t.y?v.y+ray.y*t.x:v.x+ray.x*t.y;
   float refl=(glow(height-.25,.09)+glow(height-.77,.13)+glow(height-3.11,.18))*.30;
   refl+=glow(abs(crossPos)-1.38,.085)*.20*step(height,3.2);
   c+=hue*hit*refl*saturate(1.25-eye.y);
   c+=float3(.055,.075,.12)*pow(1.-saturate(eye.y),2.);
   float2 delta=p.xz-goal;
   c+=float3(1.,.53,.07)*(.7*glow(length(delta)-1.45,.14)+.33*glow(abs(delta.x)-1.42,.21)*saturate(1.+delta.y*.2)*step(delta.y,1.7));
   c+=float3(.95,.55,.16)*.30*glow(delta.x,.45)*glow(delta.y+1.36,.82);
   c+=float3(.065,.85,1)*.45*glow(length(p.xz-2.)-1.28,.13);
   return c;
 }
 // TEXCOORD0.x selects metal, lamps, light rails, panels, deck, skyline or sky.
 float4 frag(varyingData i):SV_Target{
   float3 p=i.p, n=normalize(i.n), eye=normalize(i.eye);
   float mode=i.mode.x;
   float goal=max(30.,i.mode.y);
   float3 hue=spectrum(p.xz);
   float3 c=i.tint.rgb;
   float pulse=1.+.15*_Pulse*sin(_Time.y*1.8+p.x*.5+p.z*.33);
   // Fade the bases of the towers into the same cloud layer as the lower sky.
   float3 haze=float3(.06,.085,.22);
   UNITY_BRANCH if(mode>=4.5 && eye.y>.02){
     float2 plane=eye.xz/max(.1,eye.y);
     float mist=wave(plane*2.4+float2(1.,5.));
     haze=lerp(float3(.05,.07,.19),float3(.22,.29,.59),mist);
   }
   UNITY_BRANCH if(mode>5.5) {
     UNITY_BRANCH if(eye.y>.45) c=haze;
     else c=lerp(sky(-eye),haze,smoothstep(.03,.45,eye.y));
   }
   else if(mode>4.5){
     float2 w=float2((abs(n.x)>.5?p.z:p.x)*2.,p.y*2.5);
     float h=hash(floor(w));
     c+=float3(.27,.53,.86)*step(.79,h)*step(.4,frac(w.x))*step(.4,frac(w.y));
     c+=float3(.11,.15,.33)*glow(frac(w.x*.25),.054);
     c=lerp(c,float3(.18,.22,.49),saturate(.26-p.y*.033));
     c=lerp(c,haze,smoothstep(13.,45.,-p.y));
   }
   else if(mode>3.5) c=deck(p,eye,i.edges,hue,goal);
   else if(mode>2.5){
     float x=frac((abs(n.x)>.5?p.z:p.x)*.25)*4.-2.;
     float2 sector=floor((p.xz+abs(n.xz)*.5)/4.);
     float variant=hash(sector+float2(5.,3.));
     if(sector.x==0. && sector.y==4.)variant=.87;
     c=panel(x,p.y,hue,variant);
     float lightDistance=length(p-float3(goal,1.82,goal+1.24));
     c+=float3(1,.47,.074)*glow(lightDistance-1.53,.45)*.6;
     c+=.13*pow(saturate(1.-abs(dot(n,eye))),3.);
   }
   else if(mode>1.5) c=hue*(1.+.3*pulse)+.16;
   else if(mode>.5) {
     c*=pulse*1.14;
     if(p.x>27.&&p.z>27.&&p.y>1.&&p.y<8.) c*=.89+.27*n.y+.16*n.x;
   }
   else{
     float l=saturate(dot(n,normalize(float3(-.38,.88,-.29))));
     c*=.58+.49*l;
     c+=float3(.11,.16,.27)*pow(1.-saturate(dot(n,eye)),3.);
     c+=hue*.055;
   }
   if(mode<4.5)c=lerp(c,float3(.34,.37,.68),saturate((length(i.eye)-15.)*.0027));
   #ifndef UNITY_COLORSPACE_GAMMA
   c=GammaToLinearSpace(max(c,0.));
   #endif
   return float4(c,1);
 }
 ENDCG
 }
 }
}
