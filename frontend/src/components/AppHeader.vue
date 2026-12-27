<script setup>
import { ClipboardList, LogIn, Plus } from '@lucide/vue'
</script>

<template>
  <header>
    <nav aria-label="Основная навигация">
      <div class="brand"><img src="/pump.svg" alt="" width="40" height="40">
        <div>Казань-1<small>Насосная станция № 1</small></div>
      </div>
      <router-link to="/">
        <ClipboardList aria-hidden="true"/>Заявки
      </router-link>
      <router-link to="/new">
        <Plus aria-hidden="true"/>Создать
      </router-link>
      <router-link to="/login">
        <LogIn aria-hidden="true"/>Вход
      </router-link>
    </nav>
  </header>
</template>
