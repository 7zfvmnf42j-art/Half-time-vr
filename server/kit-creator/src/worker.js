import { DurableObject } from "cloudflare:workers";

const json=(data,status=200)=>new Response(JSON.stringify(data),{status,headers:{"content-type":"application/json; charset=utf-8","access-control-allow-origin":"*","access-control-allow-methods":"GET,POST,PATCH,OPTIONS","access-control-allow-headers":"content-type,authorization","cache-control":"no-store"}});
const clean=(v,n)=>typeof v==="string"?v.trim().replace(/[\u0000-\u001f\u007f]/g," ").slice(0,n):"";
const statuses=new Set(["approved","changes requested","declined"]);
const hex=v=>/^#[0-9a-f]{6}$/i.test(v||"");

export class KitStore extends DurableObject {
 async fetch(request){
  const u=new URL(request.url),p=u.pathname.split("/").filter(Boolean);
  if(request.method==="OPTIONS")return json({});
  if(request.method==="POST"&&u.pathname==="/api/kits"){
   const raw=await request.text();if(raw.length>12000)return json({error:"Kit submission is too large."},413);
   let b;try{b=JSON.parse(raw)}catch{return json({error:"Invalid submission."},400)}
   const kit={id:"OTK-"+crypto.randomUUID().replace(/-/g,"").slice(0,8).toUpperCase(),creator:clean(b.creator,40),discord:clean(b.discord,60),team:clean(b.team,40),shirt:clean(b.shirt,7),shorts:clean(b.shorts,7),socks:clean(b.socks,7),pattern:clean(b.pattern,20),number:clean(b.number,2),name:clean(b.name,14),status:"pending",createdAt:new Date().toISOString(),code:"",note:""};
   if(!kit.creator||!kit.discord||!kit.team||![kit.shirt,kit.shorts,kit.socks].every(hex)||!["plain","stripes","hoops","split"].includes(kit.pattern))return json({error:"Complete all fields and choose valid colours."},400);
   await this.ctx.storage.put("kit:"+kit.id,kit);const ids=await this.ctx.storage.get("kit_index")||[];ids.unshift(kit.id);await this.ctx.storage.put("kit_index",ids.slice(0,300));
   if(this.env.DISCORD_KIT_WEBHOOK_URL){const embed={title:"New One Touch kit submission",color:0x168bff,fields:[{name:"Submission",value:kit.id,inline:true},{name:"Creator",value:kit.creator,inline:true},{name:"Discord",value:kit.discord,inline:true},{name:"Team",value:kit.team,inline:true},{name:"Kit design",value:"Pattern: "+kit.pattern+"\nShirt: "+kit.shirt+"\nShorts: "+kit.shorts+"\nSocks: "+kit.socks+"\nName/number: "+(kit.name||"—")+" / "+(kit.number||"—")}],footer:{text:"Review in One Touch Kit Creator staff panel"}};
    try{await fetch(this.env.DISCORD_KIT_WEBHOOK_URL,{method:"POST",headers:{"content-type":"application/json"},body:JSON.stringify({username:"One Touch Kit Review",embeds:[embed],allowed_mentions:{parse:[]}})})}catch(e){console.log("Kit Discord notify failed",String(e))}
   }
   return json({id:kit.id,status:kit.status},201);
  }
  if(request.method==="GET"&&p.length===3&&p[0]==="api"&&p[1]==="kits"){
   const kit=await this.ctx.storage.get("kit:"+p[2].toUpperCase());if(!kit||kit.status!=="approved")return json({error:"Approved kit code not found."},404);
   return json({code:kit.code,creator:kit.creator,team:kit.team,shirt:kit.shirt,shorts:kit.shorts,socks:kit.socks,pattern:kit.pattern,name:kit.name,number:kit.number});
  }
  if(request.method==="GET"&&p.length===3&&p[0]==="api"&&p[1]==="codes"){
   const code=p[2].toUpperCase(),ids=await this.ctx.storage.get("kit_index")||[];
   for(const id of ids){const kit=await this.ctx.storage.get("kit:"+id);if(kit&&kit.status==="approved"&&kit.code===code)return json({code:kit.code,creator:kit.creator,team:kit.team,shirt:kit.shirt,shorts:kit.shorts,socks:kit.socks,pattern:kit.pattern,name:kit.name,number:kit.number})}
   return json({error:"Approved kit code not found."},404);
  }
  if(request.method==="GET"&&u.pathname==="/api/admin/kits"){
   if(!this.auth(request))return json({error:"Review key is not valid."},401);
   const ids=await this.ctx.storage.get("kit_index")||[],kits=[];for(const id of ids){const k=await this.ctx.storage.get("kit:"+id);if(k)kits.push(k)}return json({kits});
  }
  if(request.method==="PATCH"&&p.length===4&&p[0]==="api"&&p[1]==="admin"&&p[2]==="kits"){
   if(!this.auth(request))return json({error:"Review key is not valid."},401);
   let b;try{b=await request.json()}catch{return json({error:"Invalid review."},400)}
   const id=p[3].toUpperCase(),kit=await this.ctx.storage.get("kit:"+id);if(!kit)return json({error:"Kit submission not found."},404);
   if(!statuses.has(b.status))return json({error:"Invalid review status."},400);
   kit.status=b.status;kit.note=clean(b.note,300);kit.reviewedAt=new Date().toISOString();
   if(b.status==="approved"&&!kit.code)kit.code="OTK-"+crypto.randomUUID().replace(/-/g,"").slice(0,8).toUpperCase();
   await this.ctx.storage.put("kit:"+id,kit);return json({id,status:kit.status,code:kit.code,note:kit.note});
  }
  return json({error:"Not found."},404);
 }
 auth(r){return !!this.env.KIT_ADMIN_TOKEN&&r.headers.get("authorization")==="Bearer "+this.env.KIT_ADMIN_TOKEN}
}
export default{async fetch(request,env){return env.KIT_STORE.get(env.KIT_STORE.idFromName("one-touch-kit-store")).fetch(request)}};
