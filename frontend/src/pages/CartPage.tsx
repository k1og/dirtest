import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Card, Table, Button, Space, Typography, Popconfirm, App } from 'antd';
import { DeleteOutlined, ShoppingOutlined } from '@ant-design/icons';
import { apiClient } from '../api/client';
import { useUser } from '../hooks/useUser';
import type { CartItemResponse } from '../types/api';

const { Title } = Typography;

export const CartPage = () => {
  const { message } = App.useApp();
  const customerId = useUser();
  const queryClient = useQueryClient();

  const { data: cart, isLoading } = useQuery({
    queryKey: ['cart', customerId],
    queryFn: () => apiClient.getCart(customerId),
  });

  const removeMutation = useMutation({
    mutationFn: (data: { barcode: string; quantity: number }) =>
      apiClient.removeFromCart({ customerId, ...data }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart', customerId] });
      message.success('Товар удален из корзины');
    },
    onError: () => {
      message.error('Ошибка при удалении товара');
    },
  });

  const purchaseMutation = useMutation({
    mutationFn: () => apiClient.purchaseFromCart({ customerId }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart', customerId] });
      queryClient.invalidateQueries({ queryKey: ['products'] });
      message.success('Покупка завершена успешно!');
    },
    onError: () => {
      message.error('Ошибка при оформлении покупки');
    },
  });

  const handleRemove = (item: CartItemResponse) => {
    removeMutation.mutate({
      barcode: item.barcode,
      quantity: item.quantity,
    });
  };

  const handlePurchase = () => {
    purchaseMutation.mutate();
  };

  const columns = [
    {
      title: 'Тип',
      dataIndex: 'type',
      key: 'type',
    },
    {
      title: 'Штрихкод',
      dataIndex: 'barcode',
      key: 'barcode',
    },
    {
      title: 'Размер',
      dataIndex: 'size',
      key: 'size',
    },
    {
      title: 'Цвет',
      dataIndex: 'color',
      key: 'color',
    },
    {
      title: 'Цена',
      dataIndex: 'price',
      key: 'price',
      render: (price: number) => `${price} ₽`,
    },
    {
      title: 'Количество',
      dataIndex: 'quantity',
      key: 'quantity',
    },
    {
      title: 'Действия',
      key: 'actions',
      render: (_: unknown, record: CartItemResponse) => (
        <Popconfirm
          title="Удалить товар из корзины?"
          onConfirm={() => handleRemove(record)}
          okText="Да"
          cancelText="Нет"
        >
          <Button danger icon={<DeleteOutlined />} size="small">
            Удалить
          </Button>
        </Popconfirm>
      ),
    },
  ];

  const total = cart?.items.reduce(
    (sum, item) => sum + item.price * item.quantity,
    0
  ) || 0;

  if (isLoading) {
    return <div>Загрузка...</div>;
  }

  return (
    <div>
      <Title level={2}>Корзина</Title>
      {cart && cart.items.length > 0 ? (
        <>
          <Table
            dataSource={cart.items}
            columns={columns}
            rowKey="id"
            pagination={false}
          />
          <Card style={{ marginTop: 24 }}>
            <Space style={{ width: '100%', justifyContent: 'space-between' }}>
              <Title level={4} style={{ margin: 0 }}>
                Итого: {total} ₽
              </Title>
              <Button
                type="primary"
                size="large"
                icon={<ShoppingOutlined />}
                onClick={handlePurchase}
                loading={purchaseMutation.isPending}
              >
                Оформить покупку
              </Button>
            </Space>
          </Card>
        </>
      ) : (
        <Card>
          <div style={{ textAlign: 'center', padding: '50px' }}>
            <p>Корзина пуста</p>
          </div>
        </Card>
      )}
    </div>
  );
};
