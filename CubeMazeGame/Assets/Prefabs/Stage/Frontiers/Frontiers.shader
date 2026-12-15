Shader "CubeMaze/Frontiers"
{
 Properties
 {
    _World ("World", Float) = 0
    _A ("Primary", Vector) = (1,0.7,0.3,1)
    _B ("Secondary", Vector) = (0.3,1,1,1)
    _Stone ("Hull", Vector) = (0.4,0.4,0.6,1)
    _Zenith ("Zenith", Vector) = (0.1,0.2,0.5,1)
    _Horizon ("Horizon", Vector) = (0.3,0.5,0.8,1)
 }
 SubShader
 {
    Tags { "RenderType"="Opaque" }
    Pass
    {
    Cull Off
    CGPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #pragma target 3.0
    #include "UnityCG.cginc"
    float _World;
    float3 _A, _B, _Stone, _Zenith, _Horizon;
    struct Input {float4 pos:POSITION; float3 n:NORMAL; float4 c:COLOR; float2 uv:TEXCOORD0;};
    struct Data {float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float3 c:TEXCOORD2; float2 mode:TEXCOORD3; float3 eye:TEXCOORD4;};
    Data vert(Input i){
        Data o; o.pos=UnityObjectToClipPos(i.pos);o.p=i.pos.xyz;o.n=i.n;o.c=i.c.rgb;
        o.mode=i.uv; o.eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz-o.p;return o;
    }
    float hash(float2 p){
        float3 q=frac(p.xyx*float3(.1031,.103,.0973));q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
    }
    float noise(float2 p){
        float2 u=frac(p),k=floor(p); u=u*u*(3.-2.*u);
        return lerp(lerp(hash(k),hash(k+float2(1,0)),u.x),lerp(hash(k+float2(0,1)),hash(k+1),u.x),u.y);
    }
    float fog(float2 p){return noise(p)*.52+noise(p*2.2)*.28+noise(p*4.7)*.14+noise(p*11.)*.06;}
    float glow(float d,float r){return exp2(-abs(d)/r);}
    float stroke(float d,float r){return 1.-smoothstep(r,r+.012,abs(d));}
    float lightLine(float d){return .94*stroke(d,.014)+.44*glow(d,.065);}
    float stars(float2 uv){
        float2 pixel=frac(uv)-.18-.64*float2(hash(floor(uv)+7),hash(floor(uv)+3));
        return step(.74,hash(floor(uv)))*glow(length(pixel),.032);
    }
    float3 sky(float3 d){
        float2 uv=d.xz/(.35+abs(d.y));
        float h=saturate(1.-abs(d.y)*1.6);
        float cloud=fog(uv*2.8+float2(1,2));
        float3 col=lerp(_Zenith,_Horizon,h*h);
        col+=_B*(cloud-.38)*.32;
        if(_World==2){
            float shade=noise(float2(uv.x*13+uv.y*4+_Time.y*.15,uv.y*1.7));
            return col+float3(.08,.44,.56)*saturate(d.y+.35)*(.27+shade*shade)+stars(uv*16+_Time.y*.07)*.63;
        }
        col+=stars(uv*40.)+stars(uv*89.)*.5;
        col+=_A*glow(d.y-.16-.13*cloud-.07*sin(d.x*6.),.052)*cloud*.44;
        float3 axis=normalize(float3(_World==4?0:-.31,_World==1?.34:.29,1));
        float3 u=normalize(cross(float3(0,1,0),axis));
        float2 p=float2(dot(d,u),dot(d,cross(axis,u)))/(_World==1?.32:(_World==3?.15:.195));
        float r=length(p);
        if(dot(d,axis)>.76){
            if(_World==1){
                float2 q=mul(float2x2(.95,-.31,.31,.95),p);
                float ring=length(q*float2(1,5.1));
                float3 rings=lerp(_A,_B,.55)*(.62*stroke(ring-1.53,.105)+.78*stroke(ring-1.27,.016)+.4*glow(ring-1.72,.014));
                if(r<1.){
                    float3 n=float3(q,sqrt(1.-r*r));
                    float bands=fog(float2(q.x*2,q.y*16));
                    col=lerp(float3(.06,.04,.17),float3(1,.45,.17)+bands*.43,saturate(dot(n,normalize(float3(-.7,.5,.12)))) );
                }
                if(r>=1.||q.y<0)col+=rings;
                col+=_A*glow(r-1.,.04);
            }else if(_World==4){
                col+=_A*glow(r-1.,.36)*(.4+cloud*1.5);
                if(r<1)col=_Zenith*.52;
                col+=float3(1,.74,.23)*(glow(r-1,.025)*2.+glow(r-.97,.12)*.46);
            }else{
                col+=_B*glow(r-1.,.28)*.54;
                if(r<1.)col=lerp(float3(1,.94,.82),float3(1,.76,.63),cloud);
                if(_World==0)col+=float3(1,.9,.46)*(stroke(r-1.21,.006)+stroke(r-1.48,.004));
            }
        }
        return col;
    }
    float3 panel(float2 p,float3 tint){
        float2 a=abs(p);float radius=length(p);
        float angle=atan2(p.y,p.x+.00001);
        float3 c=_Stone*(.68+.21*p.y)+.024*noise(p*26.);
        float frame=max(max(a.x-1.51,a.y-.86),a.x+a.y-2.14);
        float glyph=0;
        if(_World==0){
            float arch=max(a.x-.75,max(p.y+a.x*.62-.84,-p.y-.86));
            c=lerp(c,float3(.115,.125,.32)+_B*.19*glow(arch,.15),step(arch,0.));
            c+=_A*(lightLine(arch)*.83+stroke(arch-.095,.013));
            glyph=abs(a.x+a.y*.54-.235);
            c+=_B*(lightLine(glyph)+.53*stroke(a.x,.012)*step(a.y,.7));
        }else if(_World==1){
            c*=.72+.25*step(.7,a.x);
            float cut=a.x-.89-max(0.,a.y-.45)*.78;
            c+=_B*lightLine(cut)*.33;
            c+=_A*(lightLine(radius-.48)+stroke(radius-.61,.018)*step(.38,frac(angle*6.36)));
            c+=_B*(glow(radius,.19)+.7*stroke(radius-.19,.024)+stroke(a.y,.012)*step(.56,a.x));
        }else if(_World==2){
            float2 grid=float2(p.x,p.y+.08*sin(p.x*4+_Time.y*.8));
            float v=fog(grid*4.+_Time.y*.17);
            c+=_A*(.2*v+.6*glow(v-.63,.027));
            float shell=abs(radius-.46-.1*cos(angle*6.+_Time.y*.55));
            c+=_B*lightLine(shell)+_A*glow(radius,.16);
            c+=_A*glow(a.y-.74,.06);
        }else if(_World==3){
            c=lerp(c,float3(.9,.38,.34),.45*step(a.x,1.38));
            c+=_A*.17*glow(a.x-1.3,.24);
            c*=1.-.52*step(.54,a.x)*max(stroke(frac(a.x*4.)-.5,.052),stroke(frac(a.y*4.)-.5,.044));
            float petal=radius-.32-.132*cos(5.*angle-1.56);
            c+=_A*(lightLine(petal)+.25*step(petal,0.))+_B*glow(radius,.13);
        }else{
            float hex=max(a.x*.866+a.y*.5,a.y);
            c+=_A*(lightLine(hex-.55)+glow(hex-.29,.13)*.68+stroke(hex-.32,.032));
            c+=_B*lightLine(a.x-1.2+.4*a.y)*step(.75,a.x);
            c+=_A*stroke(a.y-.13,.089)*step(.65,a.x)*step(.45,frac(p.x*5.+p.y*3.));
        }
        c+=tint*(.6*lightLine(frame)+.26*lightLine(a.y-1.02));
        return c;
    }
    float4 frag(Data i):SV_Target{
        float3 p=i.p,n=normalize(i.n),v=normalize(i.eye),c=i.c;
        float m=i.mode.x;
        float2 cell=frac(p.xz*.25)*4.-2.;
        float pulse=.95+.08*sin(p.x*.8+p.z*.65+_Time.y*2.);
        UNITY_BRANCH if(m>3.5) c=sky(-v);
        else if(m>2.5){
            float2 a=abs(cell);float k=max(a.x,a.y);
            float bevel=max(k-1.715,a.x+a.y-3.);
            float3 baseTone=lerp(float3(.048,.07,.14),_Stone,.23);
            c=baseTone+.025*noise(p.xz*4.);
            c+=_A*(.16*lightLine(bevel)+.08*glow(k-1.93,.14));
            c+=_B*lightLine(k-.15)*.46;
            c+=.12*pow(1.-saturate(v.y),2.);
            if(_World==2)c+=_A*glow(fog(p.xz*1.5+_Time.y*.13)-.54,.025)*.22;
            if(_World==3)c+=float3(.15,.073,.032)*step(.12,frac(p.x*2.));
            if(_World==4)c+=_A*glow(k-2.,.026)*.88;
            c+=_B*lightLine(length(p.xz-2.)-1.26);
            // UV.y stores the goal coordinate on expanded decks. Lv.1 uses 30.
            float ring=length(p.xz-max(30.,i.mode.y))-1.4;
            c+=float3(1,.69,.11)*(lightLine(ring)+.44*glow(ring,.32));
        }else if(m>1.5){
            c=panel(float2(abs(n.x)>.5?cell.y:cell.x,p.y-1.25),i.c*pulse);
        }else if(m>.5)c*=pulse*1.22;
        else{
            float l=saturate(dot(n,normalize(float3(-.55,.87,-.36))));
            c*=.63+.56*l;
            c+=_B*.125*pow(1.-saturate(abs(dot(n,v))),3.);
        }
        // Keep the tops of the walls visible when the full maze is shown.
        if(unity_OrthoParams.w>.5 && m<1.5 && p.y>2.4 && n.y>.9)
            c=max(c,lerp(_A,_B,.45)*.82);
        if(m<3.5 && unity_OrthoParams.w<.5)c=lerp(c,_Horizon,.62*smoothstep(19.,92.,length(i.eye)));
        #ifndef UNITY_COLORSPACE_GAMMA
        c=GammaToLinearSpace(max(0.,c));
        #endif
        return float4(c,1);
    }
    ENDCG
    }
 }
}
