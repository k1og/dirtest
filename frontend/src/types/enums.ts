export const ProductSize = {
  XS: 'XS',
  S: 'S',
  M: 'M',
  L: 'L',
  XL: 'XL',
} as const;

export type ProductSizeType = typeof ProductSize[keyof typeof ProductSize];

export const ProductSizeOptions = [
  { label: 'XS', value: ProductSize.XS },
  { label: 'S', value: ProductSize.S },
  { label: 'M', value: ProductSize.M },
  { label: 'L', value: ProductSize.L },
  { label: 'XL', value: ProductSize.XL },
];
