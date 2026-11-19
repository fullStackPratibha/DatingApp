using API.Entities;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public class MemberController(IMemberRepository memberRepository) : BaseApiController
{
    [HttpGet] //localhost:5001/api/member
    public async Task<ActionResult<IReadOnlyList<Member>>> GetMembers()
    {
        return Ok(await memberRepository.GetMembersAsync());
    }
    
    [HttpGet("{id}")] //localhost:5001/api/member/{id}
    public async Task<ActionResult<AppUser>> GetMember(string id)
    {
        var member = await memberRepository.GetMemberByIdAsync(id);
        if(member == null) return NotFound();
        return Ok(member);
        
    }

    [HttpGet("{id}/photos")]
    public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhoto(string id)
    {
        return Ok(await memberRepository.GetPhotoForMemberAsync(id));
    }

}