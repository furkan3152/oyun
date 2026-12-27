import sys; from PIL import Image
out,crop,cols,*fs=sys.argv[1:]; x0,y0,x1,y1=map(int,crop.split(',')); cols=int(cols); w,h=x1-x0,y1-y0; S=Image.new('RGB',(cols*w,((len(fs)+cols-1)//cols)*h))
for i,f in enumerate(fs): S.paste(Image.open(f).convert('RGB').crop((x0,y0,x1,y1)),((i%cols)*w,(i//cols)*h))
S.save(out)
