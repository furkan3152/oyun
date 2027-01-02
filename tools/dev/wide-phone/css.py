import re,sys
s=open('/home/user/oyun/game/Assets/Art/UI/ow_ui.uss',encoding='utf8').read()
s=re.sub(r'-unity-font-definition: url\("Fonts/([^"]+)\.ttf"\)',r"font-family: '\1'",s)
s=re.sub(r'-unity-text-align: \w+-(left|center|right)',r'text-align: \1',s)
s=re.sub(r'-unity-[a-z-]+: [^;]+;','',s)
s=re.sub(r'\bLabel\b','.unity-label',s)
fonts=''.join("@font-face{font-family:'%s';src:url('file:///home/user/oyun/game/Assets/Art/UI/Fonts/%s.ttf')}\n"%(f,f) for f in ['Onest-Regular','Onest-SemiBold','Corben-Bold','DotGothic16-Regular','OvertheRainbow'])
base="""*{box-sizing:border-box}
#ref div{display:flex;flex-direction:column;position:relative;align-items:stretch;min-width:0;min-height:0;flex-shrink:1;border-width:0;border-style:solid;border-color:transparent;background-repeat:no-repeat;background-size:100% 100%;align-content:flex-start}
#ref .unity-label{display:block}
"""
# our class rules must win over the base above
s=re.sub(r'(^|\})([^{}@]+)\{',lambda m:m.group(1)+','.join('#ref '+x.strip() for x in re.sub(r'/\*.*?\*/','',m.group(2),flags=re.S).split(','))+'{',re.sub(r'/\*.*?\*/','',s,flags=re.S))
open(sys.argv[1]+'/ui.css','w',encoding='utf8').write(fonts+base+s+"\n#ref .fill{position:absolute}\n")
