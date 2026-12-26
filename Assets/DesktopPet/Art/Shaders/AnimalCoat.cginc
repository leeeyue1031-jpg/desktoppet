// Rest-space masks stay continuous as the animated body turns.
// Explicit edits expand one- and two-colour presets without repainting legacy looks.
float4 _CoatEdits; // x: secondary, y: marking

float noiseF(float3 p) {
    return sin(7*p.x+3*p.y)*cos(5*p.z-3*p.y)+.41*sin(13*p.y+6*p.z+2*p.x);
}
float edge(float d) { return smoothstep(-.024,.024,d); }
float3 fur(float3 p, float part,float coat,float3 base,float3 second,float3 mark) {
    float x=abs(p.x),z=p.z,y=p.y;
    float n=noiseF(p), front=edge(-y-.05);
    float muzzle=edge(.44-x+(.04*n))*edge(1.62-z);
    float bib=front*edge(.52-abs(p.x)*1.4+.12*n)*edge(1.52-z);
    float socks=edge(.245-z+.026*n);
    float blaze=front*edge(.115+.38*max(0,1.87-z)-x+.025*n);
    float cap=edge(z-1.50+.09*n)*max(1-front,1-blaze);
    float a=0,b=0;
    if(coat<3.5) {
        if(_CoatEdits.x==0 && _CoatEdits.y==0) return base;
    } else if(coat==4 || coat==5 || coat==10 || coat==11 || coat==20) {
        float patch=noiseF(p*1.28)+.60*(z-1);
        a=edge(patch-.10)*(1-.75*bib);
        if(coat==10 || coat==11)b=edge(noiseF(p*1.51+2.4)-.24)*(1-.65*bib);
        if(coat==20){b=edge(noiseF(p*2.25)-.78);a=0;}
    } else if(coat==6 || coat==14 || coat==18){
        a=max(bib,max(socks,blaze*edge(1.91-z)));
        if(coat==14)b=max(cap,edge(x-.53)*edge(z-1.55));
    } else if(coat>=7 && coat<=9 || coat==22){
        float stripe=cos(z*25+3.3*cos(5*p.x)+3*y+.7*n);
        float flank=max(edge(x-.32),max(edge(y-.02),edge(z-1.76)));
        b=edge(stripe-.44)*flank*(1-.78*bib);
        a=max(.86*bib,socks*.7);
        if(coat==22){a=front*max(muzzle,.87*edge(1-length(float2((x-.36)/.20,(z-1.62)/.12))));b=part==3?edge(stripe-.12):max(edge(.75-z),part==5?1:0);}
    } else if(coat==12 || coat==24 || coat==13){
        float mask=front*edge(1-length(float2(p.x/.46,(z-1.51)/.29)));
        b=max(mask,max(socks,part==2 || part==3 ? .95:0));
        if(coat==13)b*=1-max(blaze,bib);
        a=.5*edge(x-.34)*edge(z-1.3);
    } else if(coat==21){
        b=max(.80*front*edge(1-length(float2((x-.27)/.17,(z-1.51+.2*(x-.27))/.195))),
              max(socks,part==2 || part==3 || part==5 ? 1:0));
    } else if(coat==23){
        a=max(front*blaze,edge(.70-z)*edge(z-.28));
        b=max(socks,part==2 ? 1:0);
    } else if(coat==25){a=max(bib,max(socks,muzzle*front));}
    else {
        a=max(bib,max(socks,front*muzzle*edge(1.52-z)));
        if(coat==16)a=max(a,blaze*edge(1.86-z));
        if(coat==17)b=max(cap,edge(y-.09+.08*n)*edge(z-.41));
        if(coat==19){a=max(a,blaze);b=max(cap,edge(y+.03)*edge(z-.34));}
    }
    // Plain, Dalmatian and panda coats have no native secondary mask.
    // Keep the belly patch visible above and below a chest ornament.
    if (_CoatEdits.x > 0 && (coat < 3.5 || coat == 20 || coat == 21)) {
        if (part == 7) a = front * edge(.33 - length(float2(x, (z - .56) * .76)));
        if (part == 6) a = socks;
    }

    // On coats with no marking channel, paint the outer ears and a scalloped
    // forehead cap. Including the head keeps the swatch useful without ears.
    if (_CoatEdits.y > 0 && (coat <= 6 || coat == 15 || coat == 16 || coat == 18 || coat == 25)) {
        if (part == 2) b = 1;
        if (part == 1) {
            float hairline = 1.84 + .055 * cos(12 * x) - .12 * x;
            b = edge(z - hairline) * (1 - a);
        }
    }
    return lerp(lerp(base,second,saturate(a)),mark,saturate(b));
}
