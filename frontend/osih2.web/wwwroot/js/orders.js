/**
 * Handles client-side interaction for order selection and display
 */

function selectOrder(orderId) {
    if (!orderId) {
        displayError('Order ID is required');
        return;
    }

    fetch(`/Index?handler=SelectOrder&orderId=${encodeURIComponent(orderId)}`)
        .then(response => {
            if (!response.ok) {
                if (response.status === 404) {
                    throw new Error('Order not found');
                } else {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }
            }
            return response.json();
        })
        .then(order => displayOrderDetails(order))
        .catch(error => {
            console.error('Error:', error);
            displayError(`Failed to load order details: ${error.message}`);
        });
}

function displayOrderDetails(order) {
    const statusBadgeClass = getStatusBadgeClass(order.status);
    const systemBadgeClass = order.sourceSystem === 'SystemA' ? 'bg-primary' : 'bg-info';
    
    const html = `
        <div class="card">
            <div class="card-body">
                <h5 class="card-title">${escapeHtml(order.orderId)}</h5>
                <hr>
                <dl class="row">
                    <dt class="col-sm-4">Customer:</dt>
                    <dd class="col-sm-8">${escapeHtml(order.customerName)}</dd>
                    
                    <dt class="col-sm-4">System:</dt>
                    <dd class="col-sm-8">
                        <span class="badge ${systemBadgeClass}">${escapeHtml(order.sourceSystem)}</span>
                    </dd>
                    
                    <dt class="col-sm-4">Order Date:</dt>
                    <dd class="col-sm-8">${escapeHtml(order.orderDate)}</dd>
                    
                    <dt class="col-sm-4">Total Amount:</dt>
                    <dd class="col-sm-8">$${parseFloat(order.totalAmount).toFixed(2)}</dd>
                    
                    <dt class="col-sm-4">Status:</dt>
                    <dd class="col-sm-8">
                        <span class="badge ${statusBadgeClass}">${escapeHtml(order.status)}</span>
                    </dd>
                </dl>
            </div>
        </div>
    `;
    document.getElementById('orderDetails').innerHTML = html;
}

function displayError(message) {
    const html = `
        <div class="alert alert-danger alert-dismissible fade show" role="alert">
            ${escapeHtml(message)}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </div>
    `;
    document.getElementById('orderDetails').innerHTML = html;
}

function getStatusBadgeClass(status) {
    switch (status) {
        case 'Pending':
            return 'bg-warning';
        case 'Processing':
            return 'bg-info';
        case 'Shipped':
            return 'bg-primary';
        case 'Completed':
            return 'bg-success';
        case 'Cancelled':
            return 'bg-danger';
        default:
            return 'bg-secondary';
    }
}

function escapeHtml(text) {
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text ? text.replace(/[&<>"']/g, m => map[m]) : '';
}
