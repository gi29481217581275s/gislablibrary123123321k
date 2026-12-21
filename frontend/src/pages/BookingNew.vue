<template>
  <section class="screen">
    <h2>Создать бронь</h2>
    <form @submit.prevent class="form">
      <label for="title">Заголовок (5–80 символов)</label>
      <input id="title" name="title" type="text" autofocus>

      <label for="resourceId">Номер ресурса</label>
      <input id="resourceId" name="resourceId" type="number" min="1">

      <label for="description">Описание (10–500 символов)</label>
      <textarea id="description" name="description" rows="4"></textarea>

      <button type="submit">Создать</button>
    </form>
  </section>
</template>

<style scoped>
.screen h2 { font-size: 1.1rem; }
.form { display: flex; flex-direction: column; gap: 6px; max-width: 420px; }
.form label { font-weight: 600; margin-top: 8px; }
.form input, .form textarea { padding: 6px 8px; border: 1px solid #bbb; border-radius: 4px; font: inherit; }
.form button { margin-top: 12px; padding: 8px 14px; border: 1px solid #4a7bd0; background: #4a7bd0; color: #fff; border-radius: 4px; cursor: pointer; align-self: flex-start; }
</style>