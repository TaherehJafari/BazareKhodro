const shoppingCartContainer = document.querySelectorAll(
  ".shoping-curt .cart-items"
);
let shoppingCartItems = [];

//components
function CartItemComponent(item) {
  return `
        <div class="cart-item">
            <div class="cart-img">
                <a href="#">
                    <img src="${item.image}" alt="${item.title}">
                </a>
            </div>
            <div class="cart-content">
            <span class="ms-2" href="" class="pull-right cart-remove" data-id="${item.id}" onclick="handleRemoveFromCart(this)"> <i class="icofont icofont-close-circled"></i></span>
                <a href="#">${item.title}</a>
                <span>تعداد: ${item.count}</span>
                <span>قیمت: ${item.price}</span>
            </div>
        </div>
    `;
}
//functions
const renderCart = (items) => {
  if (items.length === 0) {
    for (var i = 0; i < shoppingCartContainer.length; i++) {
      shoppingCartContainer[i].innerHTML = "";
    }
    return;
  }
  let htmlItems = items.map((item) => CartItemComponent(item));
  htmlItems += `
        <div class="total">
            <span class="pull-right" dir"rtl">مبلغ کل:</span>
            <span class="pull-left">${items
              .map((item) => item.price)
              .reduce((prev, current) => {
                return parseInt(prev) + parseInt(current);
              })}</span>
        </div>
        <div class="cart-btn">
            <a href="#">تسویه</a>
        </div>`;
  for (var i = 0; i < shoppingCartContainer.length; i++) {
    shoppingCartContainer[i].innerHTML = htmlItems;
  }
  
  $(".shoping-curt-button").attr("data-count", items.length);
  
};

//events

const handleAddToCart = (e) => {
    
  e.preventDefault();
  let product = e.target;
  let isAdd = true;
  
  for (var i = 0; i < shoppingCartItems.length; i++) {
    if (shoppingCartItems[i]["id"] == product.getAttribute("data-id")) {
      isAdd = false;
      shoppingCartItems[i]["count"] = shoppingCartItems[i]["count"] + 1;
      shoppingCartItems[i]["price"] =
        parseInt(shoppingCartItems[i]["price"]) +
        parseInt(product.getAttribute("data-price"));
      
      $.ajax({
          type: "POST",
          url: "/WebMethods.aspx/AddToBasket",
          data: '{"Count":"' + shoppingCartItems[i]["count"] + '","ProductId":"' + product.getAttribute("data-id") + '","ProducerId":"' + 0 + '","cntValue":"' + 0 + '"}',
          contentType: "application/json; charset=utf-8",
          dataType: "json",
          async: true,
          cache: false,
          success: function (data) {
           
              //if (data.d.split('-')[0] != '') {
              //    alert(data.d.split('-')[0]);
              //    document.getElementById(o).value = data.d.split('-')[1];
              //}
              //  else {
              //var elm = document.querySelector('[id$="lblCountAll"]');
              // document.querySelector('[id$="lblCountAll"]').innerHTML = (parseInt(elm.innerHTML) + cnt);
              // }
          }
      });
    }
  }

  if (isAdd === true) {
     
    let item = {
      id: product.getAttribute("data-id"),
      title: product.getAttribute("data-title"),
      image: product.getAttribute("data-image"),
      price: product.getAttribute("data-price"),
      count: 1,
    };
    shoppingCartItems.push(item);

    $.ajax({
        type: "POST",
        url: "/WebMethods.aspx/AddToBasket",
        data: '{"Count":"' + 1 + '","ProductId":"' + product.getAttribute("data-id") + '","ProducerId":"' + 0 + '","cntValue":"' + 0 + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (data) {
         
            //if (data.d.split('-')[0] != '') {
            //    alert(data.d.split('-')[0]);
            //    document.getElementById(o).value = data.d.split('-')[1];
            //}
              //  else {
                //var elm = document.querySelector('[id$="lblCountAll"]');
               // document.querySelector('[id$="lblCountAll"]').innerHTML = (parseInt(elm.innerHTML) + cnt);
               // }
        }
    });
  }

 // renderCart(shoppingCartItems);
};
function handleRemoveFromCart(item) {
  let itemId = item.getAttribute("data-id");
  shoppingCartItems = shoppingCartItems.filter(
    (cartItem) => cartItem.id !== itemId
  );
  renderCart(shoppingCartItems);
    $(".shoping-curt-button").attr("data-count", shoppingCartItems.length);
}
document.querySelectorAll(".add-to-cut").forEach((item) => {
  
  item.addEventListener("click", handleAddToCart);
});


function selectedRowInGridView() {

    return confirm('آیا برای حذف مطمئن هستید؟');

}