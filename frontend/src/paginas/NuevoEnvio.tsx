import { Link, useNavigate } from 'react-router'
import { api, type Cliente, type EnvioDetalle, type Sucursal } from '../api'
import { Aviso, Campo, Formulario, useCarga } from '../comunes'

export function NuevoEnvio() {
  const navegar = useNavigate()
  const clientes = useCarga<Cliente[]>('clientes')
  const sucursales = useCarga<Sucursal[]>('sucursales')
  const error = clientes.error || sucursales.error
  if (error) return <Aviso>{error}</Aviso>
  if (!clientes.datos || !sucursales.datos) return <p className="tenue">Cargando…</p>

  const opciones = sucursales.datos.map((s) => <option key={s.id} value={s.id}>{s.nombre} ({s.ciudad})</option>)

  return (
    <>
      <h1>Registrar envío</h1>
      {clientes.datos.length === 0 && <Aviso>Primero <Link to="/clientes">registra un cliente</Link>.</Aviso>}
      {sucursales.datos.length === 0 && <Aviso>Un administrador debe registrar al menos una sucursal.</Aviso>}
      <Formulario boton="Registrar y generar guía" className="formulario tarjeta dos" alEnviar={async (c) => {
        const envio = await api<EnvioDetalle>('envios', {
          ...c, clienteId: Number(c.clienteId), sucursalOrigenId: Number(c.sucursalOrigenId),
          sucursalDestinoId: Number(c.sucursalDestinoId), pesoKg: Number(c.pesoKg),
        })
        navegar(`/envios/${envio.id}`)
      }}>
        <Campo etiqueta="Cliente que envía">
          <select name="clienteId" required defaultValue="">
            <option value="" disabled>Elige un cliente</option>
            {clientes.datos.map((c) => <option key={c.id} value={c.id}>{c.nombre}</option>)}
          </select>
        </Campo>
        <Campo etiqueta="Peso (kg)"><input name="pesoKg" type="number" min="0.01" max="1000" step="0.01" required /></Campo>
        <Campo etiqueta="Sucursal de origen">
          <select name="sucursalOrigenId" required defaultValue=""><option value="" disabled>Elige una sucursal</option>{opciones}</select>
        </Campo>
        <Campo etiqueta="Sucursal de destino">
          <select name="sucursalDestinoId" required defaultValue=""><option value="" disabled>Elige una sucursal</option>{opciones}</select>
        </Campo>
        <Campo etiqueta="Destinatario"><input name="destinatarioNombre" required maxLength={120} /></Campo>
        <Campo etiqueta="Teléfono del destinatario"><input name="destinatarioTelefono" type="tel" required maxLength={20} /></Campo>
        <Campo etiqueta="Dirección de entrega"><input name="direccionEntrega" required maxLength={300} /></Campo>
        <Campo etiqueta="Entrega estimada"><input name="fechaEntregaEstimada" type="date" required /></Campo>
      </Formulario>
    </>
  )
}
