using AutoMapper;
using Discount.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discount.Application.Commands
{
    public class DeleteDiscountByNameCommand : IRequest<bool>
    {
        public string ProductName { get; set; }
        public DeleteDiscountByNameCommand(string productName)
        {
            ProductName = productName;
        }
    }
    public class DeleteDiscountByNameCommandHandler(IDiscountRepository discountRepository) : IRequestHandler<DeleteDiscountByNameCommand, bool>
    {
        public async Task<bool> Handle(DeleteDiscountByNameCommand request, CancellationToken cancellationToken)
        {
            return await discountRepository.DeleteDiscountByProductName(request.ProductName);
        }
    }
}
