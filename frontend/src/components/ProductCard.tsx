import { Card, Button, Space, Tag, InputNumber, App } from 'antd';
import { ShoppingCartOutlined } from '@ant-design/icons';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { apiClient } from '../api/client';
import { useUser } from '../hooks/useUser';
import type { ProductResponse } from '../types/api';

interface ProductCardProps {
  product: ProductResponse;
}

export const ProductCard = ({ product }: ProductCardProps) => {
  const { message } = App.useApp();
  const [quantity, setQuantity] = useState(1);
  const customerId = useUser();
  const queryClient = useQueryClient();

  const addToCartMutation = useMutation({
    mutationFn: () =>
      apiClient.addToCart({
        customerId,
        barcode: product.barcode,
        quantity,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart', customerId] });
      message.success('Товар добавлен в корзину');
    },
    onError: () => {
      message.error('Ошибка при добавлении товара в корзину');
    },
  });

  const handleAddToCart = () => {
    if (quantity <= 0) {
      message.warning('Количество должно быть больше 0');
      return;
    }
    if (quantity > product.quantity) {
      message.warning('Недостаточно товара на складе');
      return;
    }
    addToCartMutation.mutate();
  };

  return (
    <Card
      hoverable
      title={product.productTypeName}
      extra={<Tag color="blue">{product.price} ₽</Tag>}
      actions={[
        <Space key="actions" style={{ padding: '8px' }}>
          <InputNumber
            min={1}
            max={product.quantity}
            value={quantity}
            onChange={(value) => setQuantity(value || 1)}
            style={{ width: '80px' }}
          />
          <Button
            type="primary"
            icon={<ShoppingCartOutlined />}
            onClick={handleAddToCart}
            loading={addToCartMutation.isPending}
          >
            В корзину
          </Button>
        </Space>,
      ]}
    >
      <Space orientation="vertical" style={{ width: '100%' }}>
        <div>
          <strong>Штрихкод:</strong> {product.barcode}
        </div>
        <div>
          <strong>Размер:</strong> {product.size}
        </div>
        <div>
          <strong>Цвет:</strong> {product.color}
        </div>
        <div>
          <strong>В наличии:</strong> {product.quantity} шт.
        </div>
      </Space>
    </Card>
  );
};
