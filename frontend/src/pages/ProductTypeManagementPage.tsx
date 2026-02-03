import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  Table,
  Button,
  Modal,
  Form,
  Input,
  Space,
  Typography,
  Popconfirm,
  App,
} from 'antd';
import { PlusOutlined, EditOutlined, DeleteOutlined } from '@ant-design/icons';
import { apiClient } from '../api/client';
import type { ProductTypeResponse, ProductTypeCreateRequest } from '../types/api';

const { Title } = Typography;

export const ProductTypeManagementPage = () => {
  const { message } = App.useApp();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingType, setEditingType] = useState<ProductTypeResponse | null>(null);
  const [form] = Form.useForm();
  const queryClient = useQueryClient();

  const { data: productTypes, isLoading } = useQuery({
    queryKey: ['productTypes'],
    queryFn: () => apiClient.getProductTypes(),
  });

  const createMutation = useMutation({
    mutationFn: (data: ProductTypeCreateRequest) => apiClient.createProductType(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['productTypes'] });
      message.success('Тип товара добавлен');
      setIsModalOpen(false);
      form.resetFields();
    },
    onError: () => {
      message.error('Ошибка при добавлении типа товара');
    },
  });

  const updateMutation = useMutation({
    mutationFn: ({ id, data }: { id: number; data: ProductTypeCreateRequest }) =>
      apiClient.updateProductType(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['productTypes'] });
      message.success('Тип товара обновлен');
      setIsModalOpen(false);
      setEditingType(null);
      form.resetFields();
    },
    onError: () => {
      message.error('Ошибка при обновлении типа товара');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => apiClient.deleteProductType(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['productTypes'] });
      message.success('Тип товара удален');
    },
    onError: () => {
      message.error('Ошибка при удалении типа товара');
    },
  });

  const handleAdd = () => {
    setEditingType(null);
    form.resetFields();
    setIsModalOpen(true);
  };

  const handleEdit = (type: ProductTypeResponse) => {
    setEditingType(type);
    form.setFieldsValue({
      name: type.name,
    });
    setIsModalOpen(true);
  };

  const handleDelete = (id: number) => {
    deleteMutation.mutate(id);
  };

  const handleSubmit = () => {
    form.validateFields().then((values) => {
      if (editingType) {
        updateMutation.mutate({ id: editingType.id, data: values });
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
      title: 'Название',
      dataIndex: 'name',
      key: 'name',
    },
    {
      title: 'Действия',
      key: 'actions',
      render: (_: unknown, record: ProductTypeResponse) => (
        <Space>
          <Button
            icon={<EditOutlined />}
            onClick={() => handleEdit(record)}
            size="small"
          >
            Изменить
          </Button>
          <Popconfirm
            title="Удалить тип товара?"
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
          Управление типами товаров
        </Title>
        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>
          Добавить тип товара
        </Button>
      </Space>
      <Table
        dataSource={productTypes}
        columns={columns}
        rowKey="id"
        loading={isLoading}
      />
      <Modal
        title={editingType ? 'Изменить тип товара' : 'Добавить тип товара'}
        open={isModalOpen}
        onOk={handleSubmit}
        onCancel={() => {
          setIsModalOpen(false);
          form.resetFields();
          setEditingType(null);
        }}
        confirmLoading={createMutation.isPending || updateMutation.isPending}
      >
        <Form form={form} layout="vertical">
          <Form.Item
            name="name"
            label="Название типа товара"
            rules={[{ required: true, message: 'Введите название типа товара' }]}
          >
            <Input placeholder="Например: Футболка" />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};
