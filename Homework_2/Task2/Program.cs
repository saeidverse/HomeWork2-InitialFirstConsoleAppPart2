


using Task2;

BanckAccount account = new BanckAccount();


//واریز به موجودی
account.Deposit(10000);

// برداشت بیشتر از موجودی خطا
account.Withdraw(20000);

//برداشت کمتر یا مساوی موجودی
account.Withdraw(500);


//نمایش موجودی
account.ShowBalance();