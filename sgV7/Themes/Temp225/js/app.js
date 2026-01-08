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
            <span class="ms-2" href="" class="pull-right cart-remove" data-id="${item.id}" onclick="handleRemoveFromCart(this,'1')"> <i class="icofont icofont-close-circled"></i></span>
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
            <a href="/ProductOrder.aspx">تسویه</a>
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
    var ProducerId = product.getAttribute("data-prId");
   
    for (var i = 0; i < shoppingCartItems.length; i++) {
        alert(product.getAttribute("data-price"));
    if (shoppingCartItems[i]["id"] == product.getAttribute("data-id")) {
        isAdd = false;
        shoppingCartItems[i]["count"] = parseInt(shoppingCartItems[i]["count"]) + 1;
      shoppingCartItems[i]["price"] =
        parseInt(shoppingCartItems[i]["price"]) +
            parseInt(product.getAttribute("data-price"));
      //  alert('before');
       // alert(ProducerId);
        $.ajax({
            type: "POST",
            url: "/WebMethods.aspx/AddToBasket",  ///shoppingCartItems[i]["count"]
            data: '{"Count":"' + 1 + '","ProductId":"' + product.getAttribute("data-id") + '","ProducerId":"' + ProducerId + '","cntValue":"' + shoppingCartItems[i]["count"] + '"}',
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
      alert(ProducerId);
    $.ajax({
        type: "POST",
        url: "/WebMethods.aspx/AddToBasket",
        data: '{"Count":"' + shoppingCartItems[i]["count"] + '","ProductId":"' + product.getAttribute("data-id") + '","ProducerId":"' + ProducerId + '","cntValue":"' + shoppingCartItems[i]["count"]+ '"}',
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

  renderCart(shoppingCartItems);
};
function handleRemoveFromCart(item,remove) {
    $("#LoadingSave").show();
  let itemId = item.getAttribute("data-id");
  shoppingCartItems = shoppingCartItems.filter(
    (cartItem) => cartItem.id !== itemId
  );
  
    $.ajax({
        type: "POST",
        url: "/WebMethods.aspx/DeleteFromBasket",
        data: '{"ProductId":' + itemId + ',"RemoveRecord":"' + remove + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (data) {
            var elm = document.querySelector('[id$="lblCountAll"]');
            document.querySelector('[id$="lblCountAll"]').innerHTML = (elm.innerHTML - 1);
            $("#LoadingSave").hide();
            if (window.location.href.toString().includes("ProductOrder") && remove=="1")
                location.reload();
        }
    });
    renderCart(shoppingCartItems);
    $(".shoping-curt-button").attr("data-count", shoppingCartItems.length);
   
}
document.querySelectorAll(".add-to-cut").forEach((item) => {
      item.addEventListener("click", handleAddToCart);
});

$(document).ready(function () {
  
    $.ajax({
        type: "POST",
        url: "/WebMethods.aspx/GetBasket",
        data: '{}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (data) {
            var itemcount = 0;
            if (data.d!=null && data.d.Count.length > 0)
                itemcount = data.d.Count;
          
            $(".shoping-curt-button").attr("data-count", itemcount);
            
            $.each(data.d.ProductItems, function (index, item) {
                let itemproduct = {
                    id: item.Id,
                    title:item.Title,
                    image: item.Image,
                    price: item.Price,
                    count: item.Count,
                };
                shoppingCartItems.push(itemproduct);
            });
                     
            renderCart(shoppingCartItems);
        }
       
    });

   
});

function selectedRowInGridView() {

    return confirm('آیا برای حذف مطمئن هستید؟');

}
function text_changed(textObj) {
    searchedword = textObj.value;
    alert(searchedword);
}