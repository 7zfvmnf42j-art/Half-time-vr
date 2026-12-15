const cors = {
  "access-control-allow-origin": "https://7zfvmnf42j-art.github.io",
  "access-control-allow-methods": "POST,OPTIONS",
  "access-control-allow-headers": "content-type",
  "content-type": "application/json; charset=utf-8",
  "cache-control": "no-store"
};
const reply = (data, status=200) => new Response(JSON.stringify(data), {status, headers:cors});
const clean = (v, max=500) => String(v ?? "").replace(/[\u0000-\u001f\u007f]/g, " ").trim().slice(0,max);

export default {
  async fetch(request, env) {
    if (request.method === "OPTIONS") return new Response(null,{status:204,headers:cors});
    if (new URL(request.url).pathname !== "/apply") return reply({error:"Not found"},404);
    if (request.method !== "POST") return reply({error:"Method not allowed"},405);
    if (!env.DISCORD_CC_WEBHOOK_URL) return reply({error:"Applications are temporarily unavailable."},503);
    let body;
    try { body = await request.json(); } catch { return reply({error:"Invalid form submission."},400); }
    const item = {
      creator: clean(body.creator,40),
      discord: clean(body.discord,60),
      platform: clean(body.platform,20),
      followers: clean(body.followers,20),
      content: clean(body.content,160),
      profile: clean(body.profile,300),
      reason: clean(body.reason,700)
    };
    if (Object.values(item).some(v=>!v)) return reply({error:"Please complete every field."},400);
    let profileUrl;
    try { profileUrl = new URL(item.profile); } catch { return reply({error:"Enter a valid profile link."},400); }
    if (!["https:"].includes(profileUrl.protocol)) return reply({error:"Profile link must start with https://."},400);
    if (!/^\d{1,10}$/.test(item.followers.replace(/,/g,""))) return reply({error:"Enter follower count as a number."},400);
    const embed = {
      title: "New One Touch CC application",
      color: 0x168bff,
      description: "A creator has applied to join the One Touch VR Creator programme.",
      fields: [
        {name:"Creator",value:item.creator,inline:true},
        {name:"Discord",value:item.discord,inline:true},
        {name:"Platform",value:item.platform,inline:true},
        {name:"Followers",value:item.followers,inline:true},
        {name:"Profile",value:item.profile,inline:false},
        {name:"Content type",value:item.content,inline:false},
        {name:"Why should we accept them?",value:item.reason,inline:false}
      ],
      footer:{text:"One Touch VR • CC Applications"},
      timestamp:new Date().toISOString()
    };
    try {
      const sent = await fetch(env.DISCORD_CC_WEBHOOK_URL,{
        method:"POST",
        headers:{"content-type":"application/json"},
        body:JSON.stringify({username:"One Touch CC Applications",embeds:[embed],allowed_mentions:{parse:[]}})
      });
      if (!sent.ok) {
        console.log("Discord webhook failed:",sent.status);
        return reply({error:"Discord could not receive the application. Please try again later."},502);
      }
      return reply({ok:true,message:"Application sent to the One Touch VR review team."},200);
    } catch (error) {
      console.log("Discord notification error:",String(error));
      return reply({error:"Could not send the application. Please try again later."},502);
    }
  }
};
