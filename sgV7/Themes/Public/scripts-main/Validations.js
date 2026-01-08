function ValidateEmail(inputText) {
    
   var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
    if (inputText.match(mailformat) && (inputText.length>0)) 
        return true;
        else
        return false;
    
}