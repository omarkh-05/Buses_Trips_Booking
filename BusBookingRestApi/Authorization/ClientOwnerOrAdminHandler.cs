using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace StudentApi.Authorization
{
    // This authorization handler enforces the ownership rule for student resources.
    // It checks whether the current user is either:
    // - An Admin (full access), OR
    // - The owner of the student record being requested
    /// <summary>Authorization handler for the <c>ClientOwnerOrAdmin</c> policy: succeeds for Admins or for the owner of the resource.</summary>
    public class ClientOwnerOrAdminHandler : AuthorizationHandler<ClientOwnerOrAdminRequirement, int>
    {

        /// <summary>Evaluates the requirement for a customer resource.</summary>
        /// <param name="context">Authorization context holding the authenticated user.</param>
        /// <param name="requirement">The policy requirement.</param>
        /// <param name="clientId">Id of the customer resource being accessed.</param>
        /// <returns>A completed task; the requirement succeeds when the user is in role <c>Admin</c> or the <c>NameIdentifier</c> claim equals <paramref name="clientId"/>.</returns>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ClientOwnerOrAdminRequirement requirement, int clientId)
        {
            // Admin override
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Ownership check
            /*
             يحوّل الـ claim NameIdentifier إلى رقم ويفحص إذا كان يطابق clientId المطلوب الوصول إليه.

                  هذا يضمن أن المستخدم العادي يستطيع الوصول فقط لبياناته  

                  إرجاع Task.CompletedTask:

هذا سليم لأنه ينهي handler سواء نجح أم لا.
             */
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int authenticatedclientId) && authenticatedclientId == clientId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }

    }
}