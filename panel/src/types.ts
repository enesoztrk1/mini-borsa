export type Side= "BUY"|"SELL";
export type BookLevel={
    price:number;
    quantity:number;
};
//export diger dosyalar kullanabilir.
export type Trade= {
    symbol:string;
    tradeId:string;
    price:number;//kurus
    quantity:number;
    sequence:number;
};
export type BookChange={
    side: Side;
    price:number;
    quantity:number;
};
export type BookSnapshot={
symbol:string;
sequence:number;
bids:BookLevel[];//aliskademesi
asks:BookLevel[];//satiskademesi
};

