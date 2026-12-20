import type { BookSnapshot } from "./types";

export const mockSnapshot: BookSnapshot={
    symbol:"IZMIT",
    sequence:91240,
  bids:[
        { price: 1240, quantity: 500 },
        { price: 1235, quantity: 300 },
        { price: 1230, quantity: 800 },
  ],
  asks:[
    { price: 1250, quantity: 100 },
    { price: 1260, quantity: 130 },
    { price: 1270, quantity: 400 },
  ],
};

