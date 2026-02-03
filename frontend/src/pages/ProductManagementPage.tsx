import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  Table,
  Button,
  Modal,
  Form,
  Input,
  InputNumber,
  Select,
  Space,
  Typography,
  Popconfirm,
  App,
} from 'antd';
import { PlusOutlined, EditOutlined, DeleteOutlined } from '@ant-design/icons';
import { apiClient } from '../api/client';
import { ProductSizeOptions } from '../types/enums';
import type { ProductResponse, ProductCreateRequest } from '../types/api';

const { Title } = Typography;

export const ProductManagementPage = () => {
  const { message } = App.useApp();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingProduct, setEditingProduct] = useState<ProductResponse | null>(null);
  const [form] = Form.useForm();
  const queryClient = useQueryClient();

  const { data: products, isLoading } = useQuery({
    queryKey: ['products'],
    queryFn: () => apiClient.getProducts(),
  });

  const { data: productTypes } = useQuery({
    queryKey: ['productTypes'],
    queryFn: () => apiClient.getProductTypes(),
  });

  const createMutation = useMutation({
    mutationFn: (data: ProductCreateRequest) => apiClient.createProduct(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] });
      message.success('Товар добавлен');
      setIsModalOpen(false);
      form.resetFields();
    },
    onError: () => {
      message.error('Ошибка при добавлении товара');
    },
  });

  const updateMutation = useMutation({
    mutationFn: ({ id, data }: { id: number; data: ProductCreateRequest }) =>
      apiClient.updateProduct(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] });
      message.success('Товар обновлен');
      setIsModalOpen(false);
      setEditingProduct(null);
      form.resetFields();
    },
    onError: () => {
      message.error('Ошибка при обновлении товара');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => apiClient.deleteProduct(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] });
      message.success('Товар удален');
    },
    onError: () => {
      message.error('Ошибка при удалении товара');
    },
  });

  const handleAdd = () => {
    setEditingProduct(null);
    form.resetFields();
    setIsModalOpen(true);
  };

  const handleEdit = (product: ProductResponse) => {
    setEditingProduct(product);
    form.setFieldsValue({
      barcode: product.barcode,
      price: product.price,
      color: product.color,
      size: product.size,
      productTypeId: product.productTypeId,
      quantity: product.quantity,
    });
    setIsModalOpen(true);
  };

  const handleDelete = (id: number) => {
    deleteMutation.mutate(id);
  };

  const handleSubmit = () => {
    form.validateFields().then((values) => {
      if (editingProduct) {
        updateMutation.mutate({ id: editingProduct.id, data: values });
      } else {
        createMutation.mutate(values);
      }
    });
  };

  const columns = [
    {
      title: 'ID',
      dataIndex: 'id',
      key: 'id',
    },
    {
      title: 'Штрихкод',
      dataIndex: 'barcode',
      key: 'barcode',
    },
    {
      title: 'Тип',
      dataIndex: 'productTypeName',
      key: 'productTypeName',
    },
    {
      title: 'Цена',
      dataIndex: 'price',
      key: 'price',
      render: (price: number) => `${price} ₽`,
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
      title: 'Количество',
      dataIndex: 'quantity',
      key: 'quantity',
    },
    {
      title: 'Действия',
      key: 'actions',
      render: (_: unknown, record: ProductResponse) => (
        <Space>
          <Button
            icon={<EditOutlined />}
            onClick={() => handleEdit(record)}
            size="small"
          >
            Изменить
          </Button>
          <Popconfirm
            title="Удалить товар?"
            onConfirm={() => handleDelete(record.id)}
            okText="Да"
            cancelText="Нет"
          >
            <Button danger icon={<DeleteOutlined />} size="small">
              Удалить
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <div>
      <Space style={{ marginBottom: 16, width: '100%', justifyContent: 'space-between' }}>
        <Title level={2} style={{ margin: 0 }}>
          Управление товарами
        </Title>
        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>
          Добавить товар
        </Button>
      </Space>
      <Table
        dataSource={products}
        columns={columns}
        rowKey="id"
        loading={isLoading}
      />
      <Modal
        title={editingProduct ? 'Изменить товар' : 'Добавить товар'}
        open={isModalOpen}
        onOk={handleSubmit}
        onCancel={() => {
          setIsModalOpen(false);
          form.resetFields();
          setEditingProduct(null);
        }}
        confirmLoading={createMutation.isPending || updateMutation.isPending}
      >
        <Form form={form} layout="vertical">
          <Form.Item
            name="barcode"
            label="Штрихкод"
            rules={[{ required: true, message: 'Введите штрихкод' }]}
          >
            <Input />
          </Form.Item>
          <Form.Item
            name="price"
            label="Цена"
            rules={[{ required: true, message: 'Введите цену' }]}
          >
            <InputNumber min={0} step={0.01} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item
            name="color"
            label="Цвет"
            rules={[{ required: true, message: 'Введите цвет' }]}
          >
            <Input />
          </Form.Item>
          <Form.Item
            name="size"
            label="Размер"
            rules={[{ required: true, message: 'Выберите размер' }]}
          >
            <Select
              placeholder="Выберите размер"
              options={ProductSizeOptions}
            />
          </Form.Item>
          <Form.Item
            name="productTypeId"
            label="Тип товара"
            rules={[{ required: true, message: 'Выберите тип товара' }]}
          >
            <Select
              placeholder="Выберите тип товара"
              options={productTypes?.map((type) => ({
                label: type.name,
                value: type.id,
              }))}
            />
          </Form.Item>
          <Form.Item
            name="quantity"
            label="Количество"
            rules={[{ required: true, message: 'Введите количество' }]}
          >
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};
