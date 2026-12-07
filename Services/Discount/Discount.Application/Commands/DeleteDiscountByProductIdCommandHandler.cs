using Discount.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discount.Application.Commands
{
    public class DeleteDiscountByProductIdCommand : IRequest<bool>
    {
        public string ProductId { get; set; }
        public DeleteDiscountByProductIdCommand(string productId)
        {
            productId = ProductId;
        }
    }
    public class DeleteDiscountByProductIdCommandHandler(IDiscountRepository discountRepository) : IRequestHandler<DeleteDiscountByProductIdCommand, bool>
    {
        public async Task<bool> Handle(DeleteDiscountByProductIdCommand request, CancellationToken cancellationToken)
        {
            return await discountRepository.DeleteDiscount(request.ProductId);
        }
    }
}
