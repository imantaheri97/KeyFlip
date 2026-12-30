"""Rebuild the multi-resolution KeyFlip icon with Pillow."""
from PIL import Image, ImageDraw, ImageFont
s=1024
im=Image.new("RGBA",(s,s))
d=ImageDraw.Draw(im)
mask=Image.new('L',im.size)
ImageDraw.Draw(mask).rounded_rectangle((14,14,1009,1009),237,fill=255)
for y in range(s):
    t=y/s
    d.line((0,y,s,y),fill=(int(100-39*t),int(113-46*t),int(255-28*t)))
im.putalpha(mask)
d.rounded_rectangle((62,62,630,637),150,fill='#ffffff')
font=ImageFont.truetype('src/Assets/Lalezar-Regular.ttf',596)
box=font.getbbox('A')
d.text((345-(box[2]+box[0])/2,345-(box[1]+box[3])/2),'A',font=font,fill='#504bea')
d.rounded_rectangle((425,425,954,955),147,fill='#232263',outline='#5658f3',width=32)
font=ImageFont.truetype('src/Assets/Lalezar-Regular.ttf',490)
box=font.getbbox('ف')
d.text((690-(box[2]+box[0])/2,680-(box[1]+box[3])/2),'ف',font=font,fill='white')
im.save('src/Assets/KeyFlip.ico',sizes=[(x,x) for x in (16,20,24,32,40,48,64,96,128,256)])
